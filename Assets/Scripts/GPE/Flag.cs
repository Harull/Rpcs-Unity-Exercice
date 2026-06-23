using System;
using System.ComponentModel;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

//enum FlagState
//{
//    CAPTURING, 
//    CONTESTED,
//    CAPTURED
//}

[RequireComponent(typeof(SphereCollider))]
public class Flag : NetworkBehaviour
{
    [SerializeField] float fullSoloCaptureTime = 10f;
    [SerializeField] float fullcaptureValue = 100f;
    [SerializeField] Slider slider;
    TeamManager teamManager;
    SphereCollider sphereCollider;
    
    [Category("Debug")]
    [SerializeField] NetworkVariable<float> currentCaptureValue;
    [SerializeField] int numberOfRedPlayerInside;
    [SerializeField] int numberOfBluePlayerInside;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        Debug.Log("The flag correctly spawned");
    }

    private void Start()
    {
        teamManager = TeamManager.Instance;
        sphereCollider = GetComponent<SphereCollider>();
        currentCaptureValue.OnValueChanged += UpdateCurrentValue;
        if(slider)
        {
            slider.maxValue = fullcaptureValue;
            slider.minValue = -fullcaptureValue;
        }
    }

    private void UpdateCurrentValue(float _previousValue, float _newValue) => UpdateSliderValue(_newValue);
    private void UpdateSliderValue(float _newValue)
    {
        if(slider)
            slider.value = _newValue;
    }

    private void OnTriggerEnter(Collider _other)
    {
        PlayerComponent _playerComp = _other.gameObject.GetComponentInParent<PlayerComponent>() ?? _other.gameObject.GetComponentInChildren<PlayerComponent>();
        if (!_playerComp) return;

        ulong _clientID = _playerComp.gameObject.GetComponent<NetworkObject>().OwnerClientId;
        Debug.Log("Client ID inside the flag range => " + _clientID);
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawCube(transform.position, Vector3.one/2f);
        Gizmos.DrawWireSphere(transform.position, (sphereCollider ?? GetComponent<SphereCollider>()).radius);
    }
}
