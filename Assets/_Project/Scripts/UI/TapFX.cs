// TapFX.cs
// -----------------------------------------------------------------------------
// タップ位置に出すのUIエフェクト（陰陽玉など）
//
// 仕様
//   ・生成されたら life 秒で消える（Destroy）
//   ・回転（spin 度/秒）
//   ・スケールが startScale → endScale に成長
//   ・消える直前だけ “ふわっ” と少し膨らむ（popScaleMultiplier）
//   ・最後の fadeOutDuration 秒で透明になって消える
//
// ロード画面での安定性
//   ・Time.unscaledDeltaTime を使う（TimeScale=0でも動く）
// -----------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UI;

public class TapFX : MonoBehaviour
{
    // GlobalTapFx から渡されるパラメータ
    private float life;
    private float spin;
    private float startScale;
    private float endScale;
    private float minAlpha;
    private float maxAlpha;

    // 残り時間（秒）
    private float timer;

    private Image img;
    private RectTransform rt;

    [Header("演出（消える直前の膨らみ）")]
    [SerializeField] private float popScaleMultiplier = 1.15f;

    [Header("フェードアウト時間（最後の部分）")]
    [SerializeField] private float fadeOutDuration = 0.22f;

    private void Awake()
    {
        img = GetComponent<Image>();
        rt = GetComponent<RectTransform>();

        if (img != null)
        {
            // タップ演出は入力を塞がないのが基本
            img.raycastTarget = false;
        }
    }

    /// <summary>
    /// GlobalTapFx から呼び出して再生を開始する
    /// </summary>
    public void Play(float life, float spin, float startScale, float endScale, float minAlpha, float maxAlpha)
    {
        this.life = Mathf.Max(0.01f, life);
        this.spin = spin;
        this.startScale = startScale;
        this.endScale = endScale;

        // ※ここは「自然に消える」挙動にするため 0 固定でOK
        this.minAlpha = 0f;
        this.maxAlpha = maxAlpha;

        timer = this.life;

        if (rt != null) rt.localScale = Vector3.one * startScale;
        SetAlpha(maxAlpha);
    }

    private void Update()
    {
        // ロード中でも止まらない
        float dt = Time.unscaledDeltaTime;

        timer -= dt;

        if (timer <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        float normalized = 1f - (timer / life); // 0 → 1

        // 回転
        if (rt != null) rt.Rotate(Vector3.forward * spin * dt);

        // 通常のスケール成長
        float baseScale = Mathf.Lerp(startScale, endScale, normalized);

        // 消える直前に “ふわっ” と広がる
        if (timer <= fadeOutDuration)
        {
            float fadeT = timer / Mathf.Max(0.0001f, fadeOutDuration); // 1 → 0
            float pop = Mathf.Lerp(popScaleMultiplier, 1.0f, fadeT);
            baseScale *= pop;
        }

        if (rt != null) rt.localScale = new Vector3(baseScale, baseScale, 1);

        // 最後の fadeOutDuration 秒で透明化
        if (timer <= fadeOutDuration)
        {
            float fadeT = timer / Mathf.Max(0.0001f, fadeOutDuration); // 1 → 0
            SetAlpha(fadeT * maxAlpha);
        }
    }

    private void SetAlpha(float a)
    {
        if (img == null) return;
        var c = img.color;
        c.a = Mathf.Clamp01(a);
        img.color = c;
    }
}
