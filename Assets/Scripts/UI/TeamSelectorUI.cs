using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;


//public class TeamInfo
//{
//    List<PlayerItemUI> playerItemsUI;
//    public int AvailableSlotsCount { get; set; }

//    public void InitFromLayoutGroup(VerticalLayoutGroup _from)
//    {
//        if (!_from) return;
//        playerItemsUI = _from.gameObject.GetComponentsInChildren<PlayerItemUI>().ToList();
//        AvailableSlotsCount = playerItemsUI.Count;
//    }

//    public PlayerItemUI GetFirstPlayerItemAvailable()
//    {
//        if (AvailableSlotsCount <= 0) return null;
//        return playerItemsUI.FirstOrDefault((_slot) => !_slot.IsSlotOccupied.Value);
//    }

//    public PlayerItemUI GetPlayerItemByID(ulong _playerID) => playerItemsUI.FirstOrDefault((_slot) => _slot.PlayerIDInSlot.Value == _playerID);
//    public bool PlayerIsInList(ulong _playerID) => GetPlayerItemByID(_playerID);
//}

public class TeamSelectorUI : MonoBehaviour
{
    [SerializeField] VerticalLayoutGroup redTeamList;
    [SerializeField] Button joinRedTeamButton;

    [SerializeField] VerticalLayoutGroup blueTeamList;
    [SerializeField] Button joinBlueTeamButton;

    [SerializeField] Button leaveTeamButton;
    [SerializeField] Button startGameButton;


    void Start()
    {
        Init();
    }
  

    void Init()
    {
        InitFields();
        InitEvents();
    }

    void InitFields()
    {
        TeamManager.Instance.InitTeamsExtern(redTeamList, blueTeamList);
    }

    void InitEvents()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += (id) => { startGameButton.gameObject.SetActive(TeamManager.Instance.IsServer); };
        joinRedTeamButton.onClick.AddListener(OnJoinRedTeamButtonClicked);
        joinBlueTeamButton.onClick.AddListener(OnJoinBlueTeamButtonClicked);
        leaveTeamButton.onClick.AddListener(OnLeaveTeamButtonClicked);
        startGameButton.onClick.AddListener(OnStartGameButtonClicked);
    }

    #region JoinButtons

    void OnJoinRedTeamButtonClicked() => TeamManager.Instance.TryAndJoinRedTeam();
    void OnJoinBlueTeamButtonClicked() => TeamManager.Instance.TryAndJoinBlueTeam();
    #endregion


    #region LeaveButton
    
    void OnLeaveTeamButtonClicked() => TeamManager.Instance.TryAndLeaveTeam();
    #endregion


    #region StartGameButton

    void OnStartGameButtonClicked() => TravelToSceneManager.Instance.TravelToGameScene();//could in the future add restriction, like player number in order to start the game
    
    #endregion


}
