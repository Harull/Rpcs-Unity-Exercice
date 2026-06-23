using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button hostButton;
    [SerializeField] private Button joinButton;
    [SerializeField] private TeamSelectorUI teamSelectorUI;
    private void Awake()
    {
        hostButton.onClick.AddListener(() =>
        {
            NetworkManager.Singleton.StartHost();
            Hide();
        });
        joinButton.onClick.AddListener(() =>
        {
            NetworkManager.Singleton.StartClient();
            Hide();
        });
    }

    private void Start()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += (_id) => { TeamManager.Instance.ClientUpdateAllUIs(); };
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
