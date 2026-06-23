using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(PlayerInputComponent))]
public class PlayerMovementComponent : MonoBehaviour
{
    [SerializeField] float movementSpeed = 10;
    [SerializeField] float rotationSpeed = 10;
    [SerializeField] Transform cameraTransform;

    [field: SerializeField] public bool CanMove { get; set; } = true;

    PlayerInputComponent playerInputComponent;
    Rigidbody rb;
    InputAction moveAction;
    

    void Start()
    {
        Init();
    }

    private void Init()
    {
        InitFields();
        InitEvents();
    }

    private void InitFields()
    {
        rb = GetComponent<Rigidbody>();
        playerInputComponent = GetComponent<PlayerInputComponent>();
        moveAction = playerInputComponent.MoveAction;
    }

    private void InitEvents()
    {
        playerInputComponent.LookAction.performed += Rotate;
    }

    void FixedUpdate()
    {
        if(CanMove)
            Move();
    }

    private void Move()
    {
        if (moveAction == null || !rb) return;
        Vector2 _actionValue = moveAction.ReadValue<Vector2>().normalized;
        Vector3 _flatForward = new Vector3(transform.forward.x, 0, transform.forward.z);
        Vector3 _direction = _actionValue.x * transform.right + _actionValue.y * _flatForward;
        rb.position += _direction * Time.fixedDeltaTime * movementSpeed;

    }
    public void Rotate(InputAction.CallbackContext _context)
    {
        //TODO make the rotation of the player

        if (!cameraTransform) return;
        Vector2 _mouseDelta = _context.ReadValue<Vector2>();
        float _deltaTime = Time.deltaTime;

        float _anglePitchToAdd = -_mouseDelta.y * rotationSpeed * _deltaTime;
        float _nextPitch = cameraTransform.eulerAngles.x + _anglePitchToAdd;
        if (_nextPitch < 90f || _nextPitch > 270.0f)
            cameraTransform.Rotate(Vector3.right, _anglePitchToAdd, Space.Self);

        transform.Rotate(Vector3.up, _mouseDelta.x * rotationSpeed * _deltaTime, Space.Self);
    }

}
