using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    public PlayerController characterController;
    [SerializeField] private MixingGame mixingGame;
    [SerializeField] private CinemachineInputAxisController inputController;

    private InputAction moveAction;
    private InputAction rightMouseButton;
    private InputAction mouseAction;
    private InputAction leftMouseButton;
    private InputAction interactAction;

    public event Action onInteract;
    [HideInInspector] public bool isPlayerMoving = true;

    private void Start()
    {
        interactAction = InputSystem.actions.FindAction("Interact");
        moveAction = InputSystem.actions.FindAction("Move");
        rightMouseButton = InputSystem.actions.FindAction("RMB");
        mouseAction = InputSystem.actions.FindAction("Look");
        //leftMouseButton = InputSystem.actions.FindAction("LMB");

        interactAction.performed += InteractPressed;
    }

    private void Update()
    {
        if (isPlayerMoving)
        {
            HandleMovement();
        }

        bool isclicked = rightMouseButton.IsPressed();
        if (isclicked)
        {
            inputController.enabled = true;
            Cursor.visible = false;
        }
        else
        {
            inputController.enabled = false;
            Cursor.visible = true;
        }
    }

    private void FixedUpdate()
    {
        //refactor to use events
        if (mixingGame.gameObject.activeSelf == true)
        {
            ExportMousePosition();
        }
    }

    public void ExportMousePosition()
    {
        mixingGame.CheckIfCircle(new Vector2 (Mouse.current.position.ReadValue().x, Mouse.current.position.ReadValue().y));
    }

    private void InteractPressed(InputAction.CallbackContext context)
    {
        onInteract?.Invoke();
    }

    private void HandleMovement()
    {
        Vector2 movementVector = moveAction.ReadValue<Vector2>();
        characterController.Move(movementVector);
    }


}
