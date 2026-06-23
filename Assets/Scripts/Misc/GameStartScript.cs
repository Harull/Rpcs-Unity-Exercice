using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStartScript : MonoBehaviour
{
    void Start()
    {
        SpawnPlayer();


    }

    private void SpawnPlayer() => PlayerSpawnerManager.Instance?.SpawnPlayer();
}
