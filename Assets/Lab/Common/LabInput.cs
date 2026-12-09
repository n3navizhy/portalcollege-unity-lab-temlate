using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

// Ввод, который работает и со старой, и с новой системой ввода Unity.
// Студентам менять не нужно.
public enum LabKey { Jump, Dash, Pull, Push }

public static class LabInput
{
    // WASD / стрелки → вектор (x — вправо/влево, y — вперёд/назад)
    public static Vector2 Move()
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#elif ENABLE_INPUT_SYSTEM
        var k = Keyboard.current;
        if (k == null) return Vector2.zero;
        float x = ((k.dKey.isPressed || k.rightArrowKey.isPressed) ? 1f : 0f) - ((k.aKey.isPressed || k.leftArrowKey.isPressed) ? 1f : 0f);
        float y = ((k.wKey.isPressed || k.upArrowKey.isPressed) ? 1f : 0f) - ((k.sKey.isPressed || k.downArrowKey.isPressed) ? 1f : 0f);
        return new Vector2(x, y);
#else
        return Vector2.zero;
#endif
    }

    // Клавиша нажата в этом кадре (вызывать в Update)
    public static bool Down(LabKey key)
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(ToKeyCode(key));
#elif ENABLE_INPUT_SYSTEM
        var k = Keyboard.current;
        return k != null && k[ToKey(key)].wasPressedThisFrame;
#else
        return false;
#endif
    }

    // Клавиша удерживается
    public static bool Held(LabKey key)
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKey(ToKeyCode(key));
#elif ENABLE_INPUT_SYSTEM
        var k = Keyboard.current;
        return k != null && k[ToKey(key)].isPressed;
#else
        return false;
#endif
    }

#if ENABLE_LEGACY_INPUT_MANAGER
    static KeyCode ToKeyCode(LabKey key)
    {
        switch (key)
        {
            case LabKey.Jump: return KeyCode.Space;
            case LabKey.Dash: return KeyCode.LeftShift;
            case LabKey.Pull: return KeyCode.E;
            default: return KeyCode.Q;
        }
    }
#elif ENABLE_INPUT_SYSTEM
    static Key ToKey(LabKey key)
    {
        switch (key)
        {
            case LabKey.Jump: return Key.Space;
            case LabKey.Dash: return Key.LeftShift;
            case LabKey.Pull: return Key.E;
            default: return Key.Q;
        }
    }
#endif
}
