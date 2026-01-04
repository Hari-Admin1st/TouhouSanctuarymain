using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeArea : MonoBehaviour
{
    RectTransform rt; Rect last;

    void Awake() { rt = GetComponent<RectTransform>(); Apply(); }
    void OnRectTransformDimensionsChange() { Apply(); }

    void Apply()
    {
        var s = Screen.safeArea;
        if (s == last) return;
        last = s;

        Vector2 wh = new(Screen.width, Screen.height);
        rt.anchorMin = new Vector2(s.xMin / wh.x, s.yMin / wh.y);
        rt.anchorMax = new Vector2(s.xMax / wh.x, s.yMax / wh.y);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }
}
