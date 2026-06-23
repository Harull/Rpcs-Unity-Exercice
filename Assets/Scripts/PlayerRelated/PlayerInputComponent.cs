using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputComponent : NetworkBehaviour
{
    IAA_Player iaPlayer;

    public InputAction MoveAction { get; private set; }
    public InputAction LookAction { get; private set; }
    public InputAction JumpAction { get; private set; }
    public InputAction SshootAction {  get; private set; }
    //TODO add others

    private void Awake()
    {
        iaPlayer = new IAA_Player();

        MoveAction = iaPlayer.GroundControls.Move;
        LookAction = iaPlayer.GroundControls.LookAround;
        JumpAction = iaPlayer.GroundControls.Jump;
        SshootAction = iaPlayer.GroundControls.Shoot;
    }

    private void OnEnable()
    {
        iaPlayer.Enable();

        MoveAction.Enable();
        LookAction.Enable();
        JumpAction.Enable();
        SshootAction.Enable();
    }

    private void OnDisable()
    {
        iaPlayer.Disable();
    }

}
