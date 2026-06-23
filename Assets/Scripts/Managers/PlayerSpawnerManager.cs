using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerSpawnerManager : NetworkBehaviourSingleton<PlayerSpawnerManager>
{
    [SerializeField] NetworkObject playerToSpawn;
    [SerializeField] bool spawnPlayerOnStart = true;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        Debug.Log("ON NETWORK SPAWN");
    }
    void Start()
    {
        if (!spawnPlayerOnStart) return;
        SpawnPlayer();
    }

    public void SpawnPlayer()
    {
        if (!playerToSpawn) return;
        if (NetworkManager.Singleton.IsServer)
            SpawnPlayerServerSide(NetworkManager.Singleton.LocalClientId);
        else
            SpawnPlayer_ServerRpc(NetworkManager.Singleton.LocalClientId);
    }

    [ServerRpc(RequireOwnership=false)]
    private void SpawnPlayer_ServerRpc(ulong _ownerClient) => SpawnPlayerServerSide(_ownerClient);
    private void SpawnPlayerServerSide(ulong _ownerClient) => NetworkManager.Singleton.SpawnManager.InstantiateAndSpawn(playerToSpawn, _ownerClient, true, true);
}
