using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;
public class TeamInfo
{
    List<PlayerItemUI> playerItemsUI;
    public List<PlayerItemUI> PlayerItems => playerItemsUI;
    public int AvailableSlotsCount { get; set; }

    public void InitFromLayoutGroup(VerticalLayoutGroup _from)
    {
        if (!_from) return;
        playerItemsUI = _from.gameObject.GetComponentsInChildren<PlayerItemUI>().ToList();
        AvailableSlotsCount = playerItemsUI.Count;
    }

    public PlayerItemUI GetFirstPlayerItemAvailable()
    {
        if (AvailableSlotsCount <= 0) return null;
        return playerItemsUI.FirstOrDefault((_slot) => !_slot.IsSlotOccupied.Value);
    }

    public void SpawnNetworkInTeam()
    {
        foreach (PlayerItemUI _item in playerItemsUI)
            _item.GetComponent<NetworkObject>()?.Spawn();
    }

    public PlayerItemUI GetPlayerItemByID(ulong _playerID) => playerItemsUI.FirstOrDefault((_slot) => _slot.IsSlotOccupied.Value && _slot.PlayerIDInSlot.Value == _playerID);
    public bool PlayerIsInList(ulong _playerID) => GetPlayerItemByID(_playerID);

}

public struct TeamateInfo : INetworkSerializable, System.IEquatable<TeamateInfo>
{
    public bool isUIHost;
    public FixedString32Bytes playerUsername;
    public ulong playerIDInSlot;
    public TeamateInfo(bool _isUIHost, FixedString32Bytes _playerUsername, ulong _playerIDInSlot)
    {
        isUIHost = _isUIHost;
        playerUsername = _playerUsername;
        playerIDInSlot = _playerIDInSlot;
    }
    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        //DOC here, a little above when you click the link :
        // https://docs-multiplayer.unity3d.com/netcode/current/basics/networkvariable/index.html#custom-networkvariable-implementations
        if (serializer.IsReader)
        {
            // Now de-serialize the non-complex type properties
            var reader = serializer.GetFastBufferReader();
            reader.ReadValueSafe(out isUIHost);
            reader.ReadValueSafe(out playerUsername);
            reader.ReadValueSafe(out playerIDInSlot);
        }
        else
        {
            // Now serialize the non-complex type properties
            var writer = serializer.GetFastBufferWriter();
            writer.WriteValueSafe(isUIHost);
            writer.WriteValueSafe(playerUsername);
            writer.WriteValueSafe(playerIDInSlot);
        }
    }

    public bool Equals(TeamateInfo other)
    {
        return isUIHost == other.isUIHost && playerUsername == other.playerUsername && other.playerIDInSlot == playerIDInSlot;
    }

}
public class TeamManager : NetworkBehaviourSingleton<TeamManager>
{
    NetworkList<TeamateInfo> redTeam;
    NetworkList<TeamateInfo> blueTeam;

    TeamInfo redTeamInfo = new TeamInfo();
    TeamInfo blueTeamInfo = new TeamInfo();

    protected override void Awake()
    {
        base.Awake();
        redTeam = new NetworkList<TeamateInfo>();
        blueTeam = new NetworkList<TeamateInfo>();
    }
    private void Start()
    {
        NetworkManager.Singleton.OnClientDisconnectCallback += (_id) => TryAndLeaveTeam(_id);
    }
    public void InitTeamsExtern(VerticalLayoutGroup _redTeamLayout, VerticalLayoutGroup _blueTeamLayout)
    {
        redTeamInfo.InitFromLayoutGroup(_redTeamLayout);
        blueTeamInfo.InitFromLayoutGroup(_blueTeamLayout);
    }


    public bool IsIsBlueTeam(ulong _playerID) => blueTeamInfo.PlayerIsInList(_playerID);
    public bool IsInRedTeam(ulong _playerID) => redTeamInfo.PlayerIsInList(_playerID);
    public void TryAndJoinRedTeam()
    {
        if (!IsSpawned) return;
        //Debug.Log(OwnerClientId + " | " + NetworkManager.Singleton.LocalClientId + " | " + NetworkManager.LocalClientId);
        //WARNING, OwnerClientId equals 0 atm, since we didnt implement steam i'd guess, so, we temporary use default values for development purposes 
        //TODO CHANGE IDs HERE, but also in TryAndJoinBlueTeam, and TryAndLeaveTeam
        if (IsServer)
            JoinTeam(true, $"Server Player {NetworkManager.LocalClientId}", NetworkManager.LocalClientId);
        else
            JoinTeam_ServerRpc(true, $"Client Player {NetworkManager.LocalClientId}", NetworkManager.LocalClientId);
    }
    public void TryAndJoinBlueTeam()
    {
        if (!IsSpawned) return;

        if (IsServer)
            JoinTeam(false, $"Server Player {NetworkManager.LocalClientId}", NetworkManager.LocalClientId);
        else
            JoinTeam_ServerRpc(false, $"Client Player {NetworkManager.LocalClientId}", NetworkManager.LocalClientId);

    }
    public void TryAndLeaveTeam(ulong? _id = null)
    {
        if (!IsSpawned) return;

        if (IsServer)
            LeaveTeam(_id ?? NetworkManager.LocalClientId);
        else
            LeaveTeam_ServerRpc(_id ?? NetworkManager.LocalClientId);
    }



    [ServerRpc(RequireOwnership = false)]
    private void JoinTeam_ServerRpc(bool _isRedTeam, FixedString32Bytes _userName, ulong _playerID) => JoinTeam(_isRedTeam, _userName, _playerID, false);

    private void JoinTeam(bool _isRedTeam, FixedString32Bytes _userName, ulong _playerID, bool _isHost = true)
    {
        TeamInfo _teamConcerned = _isRedTeam ? redTeamInfo : blueTeamInfo;
        if (_teamConcerned.AvailableSlotsCount <= 0) return; //TODO Maybe show a dialog box / userwidget to say that the team is full here
        LeaveTeam(_playerID);
        PlayerItemUI _freePlayerItemUI = _teamConcerned.GetFirstPlayerItemAvailable();
        Debug.Log("JoinTeam while PlayerItemUI is " + (!_freePlayerItemUI.IsSpawned ? "not" : "") + " Spawned");
        _freePlayerItemUI.PlayerUsername.Value = _userName;
        _freePlayerItemUI.PlayerIDInSlot.Value = _playerID;
        _freePlayerItemUI.IsUIHost.Value = _isHost;
        _freePlayerItemUI.IsSlotOccupied.Value = true;
        _teamConcerned.AvailableSlotsCount--;

        redTeam.Add(new TeamateInfo(_isHost, _userName, _playerID));
    }


    [ServerRpc(RequireOwnership = false)]
    private void LeaveTeam_ServerRpc(ulong _playerID) => LeaveTeam(_playerID);
    private void LeaveTeam(ulong _playerID) //from a single line of code to this just to update a count value...
    {
        TeamInfo _teamToCheck = redTeamInfo;
        PlayerItemUI _playerItemToWipe = _teamToCheck.GetPlayerItemByID(_playerID);
        if (!_playerItemToWipe)
        {
            _teamToCheck = blueTeamInfo;
            _playerItemToWipe = _teamToCheck.GetPlayerItemByID(_playerID);
        }
        if (_playerItemToWipe) //meant one corresponding player was found
        {
            _playerItemToWipe.WipeItemSlot();
            _teamToCheck.AvailableSlotsCount++;

            int _indexWhereToRemove = GetIndexOfFirstWhereIdCorresponds((_teamToCheck == redTeamInfo ? redTeam : blueTeam), _playerID);
            if (_indexWhereToRemove < 0) return;
            (_teamToCheck == redTeamInfo ? redTeam : blueTeam).RemoveAt(_indexWhereToRemove);
        }
    }

    private int GetIndexOfFirstWhereIdCorresponds(NetworkList<TeamateInfo> _listToCheck, ulong _playerID)
    {
        int _toReturn = 0;
        foreach (TeamateInfo _teamateInfo in _listToCheck)
        {
            if (_teamateInfo.playerIDInSlot == _playerID) return _toReturn;
            _toReturn++;
        }
        return -1;
    }
    
    
    public void ClientUpdateAllUIs()
    {
        if (IsServer) return;
        List<PlayerItemUI> _redTeam = redTeamInfo.PlayerItems;
        foreach (PlayerItemUI _item in _redTeam)
            _item.ClientFullUpdatesSlotUI();
        List<PlayerItemUI> _blueTeam = blueTeamInfo.PlayerItems;
        foreach (PlayerItemUI _item in _blueTeam)
            _item.ClientFullUpdatesSlotUI();

    }
    public string GetDebugSessionStr()
    {
        return "[ " + (IsOwner ? "is owner, " : "is not owner, ") + (IsServer ? "is server, " : "is not server, ") + (IsSpawned ? "is spawned, " : "is not spawned ") + " ]";
    }


}
