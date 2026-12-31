using UnityEngine;
using UnityEngine.InputSystem;

public class CameraInputHandle
{
    private readonly InputAction LookAction;

    public Vector2 CameraInput { get; private set; }

    public CameraInputHandle(PlayerInput playerInput)
    {
        LookAction = playerInput.actions.FindAction("Look", true);
    }

    public void CameraInputEnable()
    {
        LookAction.performed += OnLook;
        LookAction.canceled += OnLook;
    }

    public void CameraInputDisable()
    {
        LookAction.performed -= OnLook;
        LookAction.canceled -= OnLook;

        CameraInput = Vector2.zero;
    }

    private void OnLook(InputAction.CallbackContext context)
    {
        CameraInput = context.ReadValue<Vector2>();
    }
}