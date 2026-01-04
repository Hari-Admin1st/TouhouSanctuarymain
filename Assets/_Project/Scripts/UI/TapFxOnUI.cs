// TapFxOnUI.cs
using UnityEngine;
using UnityEngine.EventSystems;

public class TapFxOnUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] GlobalTapFx fx;
    [SerializeField] Canvas canvas;

    public void OnPointerClick(PointerEventData e)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)canvas.transform, e.position, canvas.worldCamera, out var lp);
        fx.SpawnAt(lp);
    }
}
