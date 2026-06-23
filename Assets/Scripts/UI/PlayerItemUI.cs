using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class PlayerItemUI : NetworkBehaviour
{
    public NetworkVariable<bool> IsSlotOccupied { get; set; } = new NetworkVariable<bool>(false);
    public NetworkVariable<bool> IsUIHost { get; set; } = new NetworkVariable<bool>(true);
    public NetworkVariable<FixedString32Bytes> PlayerUsername { get; set; } = new NetworkVariable<FixedString32Bytes>("Unknown User");
    public NetworkVariable<ulong> PlayerIDInSlot { get; set; } = new NetworkVariable<ulong>(0);

    [SerializeField, Category("TO SET")] GameObject elementHolder;
    [SerializeField, Category("TO SET")] Image playerHostLogo;
    [SerializeField, Category("TO SET")] Button kickFromSessionButton;
    [SerializeField, Category("TO SET")] TMP_Text textPlayerUsername;

    void Start()
    {
        Init();
    }

    void Init()
    {
        InitFields();
        InitNetworkEvents();
    }
    void InitFields()
    {
        elementHolder.SetActive(false);
        playerHostLogo.gameObject.SetActive(false);
        kickFromSessionButton.gameObject.SetActive(false);
    }
    void InitNetworkEvents()
    {
        IsSlotOccupied.OnValueChanged += OnSlotOccupiedChanged;
        IsUIHost.OnValueChanged += OnIsHostChanged;
        PlayerUsername.OnValueChanged += OnPlayerUsernameChanged;
    }

    void OnSlotOccupiedChanged(bool _oldValue, bool _newValue)
    {
        OnIsHostChanged(!IsUIHost.Value, IsUIHost.Value);
        elementHolder.SetActive(_newValue);
    }
    void OnIsHostChanged(bool _oldValue, bool _newValue)
    {
        playerHostLogo.gameObject.SetActive(_newValue);
        if(IsServer)
            kickFromSessionButton.gameObject.SetActive(!_newValue);
    }
    void OnPlayerUsernameChanged(FixedString32Bytes _oldValue, FixedString32Bytes _newValue)
    {
        textPlayerUsername.text = _newValue.ConvertToString();
    }

    public void WipeItemSlot()
    {
        IsUIHost.Value = false;
        PlayerUsername.Value = "Unknown USer";
        PlayerIDInSlot.Value = 0;
        IsSlotOccupied.Value = false;
    }

    public void ClientFullUpdatesSlotUI()
    {
        elementHolder.SetActive(IsSlotOccupied.Value);
        if (!IsSlotOccupied.Value) return;
        if (IsUIHost.Value)
            playerHostLogo.gameObject.SetActive(true);
        textPlayerUsername.text = PlayerUsername.Value.ToString();
    }

}
