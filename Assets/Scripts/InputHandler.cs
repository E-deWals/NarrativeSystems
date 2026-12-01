using System.Collections;
using TMPro;
using Unity.Cinemachine;
using Unity.Multiplayer.Center.Common.Analytics;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    public PlayerController characterController;
    public MixingGame mixingGame;
    public QuickTimeEvent QTE;
    [SerializeField] private CinemachineInputAxisController inputController;

    private InputAction moveAction;
    private InputAction rightMouseButton;
    private InputAction mouseAction;
    private InputAction leftMouseButton;
    private InputAction interactAction;

    private bool isUsed = false;
    private void Start()
    {
        interactAction = InputSystem.actions.FindAction("Interact");
        moveAction = InputSystem.actions.FindAction("Move");
        rightMouseButton = InputSystem.actions.FindAction("RMB");
        mouseAction = InputSystem.actions.FindAction("Look");
        //leftMouseButton = InputSystem.actions.FindAction("LMB");
    }

    private void Update()
    {
        Vector2 movementVector = moveAction.ReadValue<Vector2>();
        characterController.Move(movementVector);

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

        if (isUsed == true)
        {
            QTE.AddToQTEValue();
        }
    }

    private void FixedUpdate()
    {
        //refactor to use events
        if (mixingGame.gameObject.activeSelf == true)
        {
            ExportMousePosition();
        }
        if (QTE.gameObject.activeSelf == true)
        {
            if (interactAction.IsPressed())
            {
                StartCoroutine(QuickTimeEvent());
            }
        }
    }

    public void ExportMousePosition()
    {
        mixingGame.CheckIfCircle(new Vector2 (Mouse.current.position.ReadValue().x, Mouse.current.position.ReadValue().y));
    }

    private IEnumerator QuickTimeEvent()
    {
        isUsed = true;
        yield return new WaitForEndOfFrame();
        isUsed = false;


    }


}
