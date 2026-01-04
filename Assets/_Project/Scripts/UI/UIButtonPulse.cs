// UIButtonPulse.cs
//   ・ロード画面やメニューで、ボタンに呼吸するような動きを付けるscript

using UnityEngine;

public class UIButtonPulse : MonoBehaviour
{
    [SerializeField] private float scaleMin = 0.98f;
    [SerializeField] private float scaleMax = 1.02f;
    [SerializeField] private float speed = 2.0f;

    private RectTransform rt;

    private void Awake()
    {
        rt = GetComponent<RectTransform>();
    }

    private void Update()
    {
        if (rt == null) return;

        float t = (Mathf.Sin(Time.unscaledTime * speed) + 1f) * 0.5f;
        float s = Mathf.Lerp(scaleMin, scaleMax, t);
        rt.localScale = new Vector3(s, s, 1f);
    }
}
