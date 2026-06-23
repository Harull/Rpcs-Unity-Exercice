using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Rigidbody), typeof(GroundDetectionComponent))]
public class JumpComponent : MonoBehaviour
{
    // The behaviour of the jump are the following:
    // If the player jumps, he needs to be on the land to sucessfully execute the first jump.
    // In case he missed the jump from the land, he would still be able, in the case he has a double jump, to jump once in the air. (resulting in jumping only once when he has a double jump). In case he has a tripple jump, he would be able to jump twice if he missed the first "free" jump from the land.

    public event Action SimpleJumpExecuted; //this event is fired if the player jumps from the ground, essentially always the first jump
    public event Action MultiJumpExecuted; //this event is fire if the player uses like a double, or tripple jump, could be the first jump if the player for example fell into jump.

    Rigidbody rb;
    GroundDetectionComponent groundDetector;

    [SerializeField] float jumpHeight = 5;
    [SerializeField] float refreshJumpSettingsRate = 0.1f; //Variable that checks every x seconds if the player is standing on ground, allowing him to jump or not
    [SerializeField] uint jumpCountAllowed = 1;
    //float jumpCooldown //let's see if we need this in the future, or jsut to make this component work well.
    [SerializeField] int currentJumpCount = 1;
    bool canJump = false;
    bool isGrounded = false;

    void Start()
    {
        Init();
    }


    void Init()
    {
        InitFields();
        InitInvokes();
    }
    void InitFields()
    {
        rb = GetComponent<Rigidbody>();
        groundDetector = GetComponent<GroundDetectionComponent>();
        currentJumpCount = (int)jumpCountAllowed;
    }
    void InitInvokes()
    {
        InvokeRepeating(nameof(RefreshJumpIfIsOnGround), refreshJumpSettingsRate, refreshJumpSettingsRate);
    }

    public void Jump(InputAction.CallbackContext _context)
    {
        if (isGrounded && jumpCountAllowed == currentJumpCount) //if it's the first jump and he is grounded then we do a normal jump
            SimpleJumpExecuted?.Invoke();
        else if (!isGrounded)
        {
            if (jumpCountAllowed == currentJumpCount) //if it's the first jump, meaning he should have been grounded to do it we substract one jump from the player (the supposed initial one from the ground)
                currentJumpCount--;
            if (jumpCountAllowed <= 1) //if there is no double jump allowed, set can jump at false and return
            {
                canJump = false;
                return;
            }
            MultiJumpExecuted?.Invoke();
        }

        if (!canJump) return;

        rb.linearVelocity = transform.up * jumpHeight;

        currentJumpCount--;
        if (currentJumpCount <= 0)
            canJump = false;
    }

    private void RefreshJumpIfIsOnGround()
    {
        isGrounded = groundDetector.CheckIsGrounded();
        if (isGrounded)
            RefreshJumpSettings();
    }
    private void RefreshJumpSettings()
    {
        currentJumpCount = (int)jumpCountAllowed;
        canJump = true;
    }
}
