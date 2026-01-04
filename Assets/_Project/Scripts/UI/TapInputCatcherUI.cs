using UnityEngine;
using UnityEngine.InputSystem;

public class TapInputCatcherUI : MonoBehaviour
{
    private void Update()
    {
        if (Pointer.current == null) return;

        var pointer = Pointer.current;

        // タップした瞬間
        if (pointer.press.wasPressedThisFrame)
        {
            Vector2 pos = pointer.position.ReadValue();
            GlobalTapFx.Instance.SpawnAt(pos);
        }
    }
}
