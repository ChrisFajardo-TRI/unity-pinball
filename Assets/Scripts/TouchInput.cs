using UnityEngine;
using UnityEngine.InputSystem;

public static class TouchInput
{
    public static bool AnyTouchBegan()
    {
        var ts = Touchscreen.current;
        if (ts == null) return false;
        foreach (var t in ts.touches)
            if (t.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Began) return true;
        return false;
    }

    // side: -1 = left half of screen, +1 = right half
    public static bool SideHeld(int side)
    {
        var ts = Touchscreen.current;
        if (ts == null) return false;
        float mid = Screen.width * 0.5f;
        foreach (var t in ts.touches)
        {
            if (!t.isInProgress) continue;
            float x = t.position.ReadValue().x;
            if (side < 0 ? x < mid : x >= mid) return true;
        }
        return false;
    }
}
