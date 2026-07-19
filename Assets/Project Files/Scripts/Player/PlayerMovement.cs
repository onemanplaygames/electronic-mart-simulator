using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private PlayerInput _playerInput;
    private InputAction _moveAction;
    private InputAction _lookAction;
    private CharacterController _characterController;
    
    [Header("Movement")]
    public float speed = 5f;
    public float gravity = -9.81f;
    private float verticalVelocity;
    
    [Header("Mouse Look")]
    public Transform cameraTransform; // assign your Camera here
    public float mouseSensitivity = 2f;
    private float pitch = 0f; // up-down rotation
    
    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _playerInput = GetComponent<PlayerInput>();
        _moveAction = _playerInput.actions.FindAction("Move");
        _lookAction = _playerInput.actions.FindAction("Look");
    }

    private void Update()
    {
        MovePlayer();
        LookAround();
    }

    private void MovePlayer()
    {
        // WASD / Left Stick movement
        Vector2 input = _moveAction.ReadValue<Vector2>();
        Vector3 move = transform.right * input.x + transform.forward * input.y;

        // gravity
        if (_characterController.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f; // keep grounded
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        move.y = verticalVelocity;

        _characterController.Move(move * (speed * Time.deltaTime));
    }

    private void LookAround()
    {
        Vector2 look = _lookAction.ReadValue<Vector2>();
        
        // horizontal (yaw)
        transform.Rotate(Vector3.up * (look.x * mouseSensitivity));

        // vertical (pitch, clamp)
        pitch -= look.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -80f, 80f);

        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
