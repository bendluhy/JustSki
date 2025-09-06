using UnityEngine;
using UnityEngine.InputSystem;

public static class InputHelper
{
    public static bool IsGamepadActive()
    {
        // If any gamepad was used last frame, this is true
        return Gamepad.current != null && Gamepad.current.wasUpdatedThisFrame;
    }

    public static bool IsKeyboardActive()
    {
        return Keyboard.current != null && Keyboard.current.wasUpdatedThisFrame;
    }
}