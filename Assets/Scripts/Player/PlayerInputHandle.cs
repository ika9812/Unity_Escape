using System;
using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// プレイヤーの入力
/// </summary>
public class PlayerInputHandle 
{
    private PlayerInput PlayerInput;

    public Vector2 MoveInput { get; private set; }

    public bool IsJump { get; private set; }

    public event Action OnInteract;
    public PlayerInputHandle(PlayerInput playerInput)
    {
        PlayerInput = playerInput;
    }

    public void EnableInput()
    {
        PlayerInput.actions["Move"].performed += OnMove;
        PlayerInput.actions["Move"].canceled += OnMove;
        PlayerInput.actions["Jump"].performed += OnJump;
        PlayerInput.actions["Jump"].canceled += OnCanselJump;
        PlayerInput.actions["Interact"].performed += OnInteractPerformed;

    }

    public void DisableInput()
    {
        PlayerInput.actions["Move"].performed -= OnMove;
        PlayerInput.actions["Move"].canceled -= OnMove;
        PlayerInput.actions["Jump"].performed -= OnJump;
        PlayerInput.actions["Jump"].canceled -= OnCanselJump;
        PlayerInput.actions["Interact"].performed -= OnInteractPerformed;

    }

    void OnMove(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }

    private void OnJump(InputAction.CallbackContext context)
    {

        if (context.performed)
        {
            IsJump = true;
        }
    }

    public void OnCanselJump(InputAction.CallbackContext context)
    {
        if (context.canceled)
        {
            IsJump = false;
        }
    }

    public void OnInteractPerformed(InputAction.CallbackContext context)
    {
        OnInteract?.Invoke();
    }
}
