using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(PlayerInputComponent), typeof(PlayerMovementComponent), typeof(PlayerShootingComponent))]
[RequireComponent(typeof(JumpComponent))]
public class PlayerComponent : NetworkBehaviour
{
    PlayerInputComponent inputCmpnt;
    PlayerMovementComponent movementCmpnt;
    PlayerShootingComponent shootingCmpnt;
    JumpComponent jumpComponent;

    PlayerStart playerStart;
    void Start()
    {
        Init();
    }

    private void Init()
    {
        InitFields();
        InitEvents();
        InitPlayerStart();
        InitStartPosition();

        if(IsOwner)return;
        InitCamera();
        InitLayer();
    }

    private void InitFields()
    {
        inputCmpnt = GetComponent<PlayerInputComponent>();
        movementCmpnt = GetComponent<PlayerMovementComponent>();
        shootingCmpnt = GetComponent<PlayerShootingComponent>();
        jumpComponent = GetComponent<JumpComponent>();
    }

    private void InitEvents()
    {
        inputCmpnt.JumpAction.performed += jumpComponent.Jump;
    }

    private void InitPlayerStart()
    {
        PlayerStart[] _allPlayerStarts = FindObjectsByType<PlayerStart>(FindObjectsInactive.Exclude, FindObjectsSortMode.InstanceID);
        if (_allPlayerStarts.Length <= 0)
        {
            Debug.LogWarning("You have no player start set in the scene !!");
            return;
        }
        playerStart = _allPlayerStarts[(int)NetworkObjectId % _allPlayerStarts.Length];
    }
    private void InitStartPosition()
    {
        if (playerStart)
        {
            transform.position = playerStart.transform.position;
            transform.rotation = playerStart.transform.rotation;
            
        }
    }

    private void InitCamera()
    {
        Destroy(GetComponentInChildren<Camera>().gameObject);
    }

    private void InitLayer()
    {
        //TODO CHANGE WITH THE TEAM SYSTEM, Temporary to see other players
        gameObject.layer = LayerMask.NameToLayer("Enemy");

        MeshRenderer[] _allMeshRenderers = GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer _mesh in _allMeshRenderers)
            _mesh.gameObject.layer = LayerMask.NameToLayer("Enemy");
    }
}
