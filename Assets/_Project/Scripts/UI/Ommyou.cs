using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class SakuraRain : MonoBehaviour
{
    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 30f; // 1秒あたりの度数

    [Header("Fade")]
    [SerializeField, Min(0.01f)] private float fadeInTime = 1.2f;
    [SerializeField, Min(0f)] private float visibleHoldTime = 0.5f;
    [SerializeField, Min(0.01f)] private float fadeOutTime = 1.2f;
    [SerializeField, Min(0f)] private float invisibleHoldTime = 0.3f;

    [Header("Alpha")]
    [SerializeField, Range(0f, 1f)] private float minAlpha = 0f;
    [SerializeField, Range(0f, 1f)] private float maxAlpha = 1f;

    [Header("Anti-distortion")]
    [Tooltip("If true, compensates non-uniform scale in the hierarchy to avoid shear while rotating.")]
    [SerializeField] private bool compensateNonUniformScale = true;

    [Tooltip("If true, forces the Image to Preserve Aspect (recommended for YinYang).")]
    [SerializeField] private bool forcePreserveAspect = true;

    // Runtime参照
    private RectTransform _visualRT; // 回転（子）
    private Image _visualImage;      // フェード/イン・アウト（子画像）

    private float _timer;
    private Phase _phase;

    // 意図的なスケーリングと競合しないようにベーススケールをキャッシュ
    private Vector3 _visualBaseLocalScale = Vector3.one;

    private enum Phase
    {
        FadeIn,
        HoldVisible,
        FadeOut,
        HoldInvisible
    }

    private void Awake()
    {
        EnsureVisualChild();

        if (_visualImage == null || _visualRT == null)
        {
            Debug.LogError("[YinYangSpinner] Visual Image/RectTransform missing.", this);
            enabled = false;
            return;
        }

        if (forcePreserveAspect)
            _visualImage.preserveAspect = true;

        // アルファと状態を初期化
        SetAlpha(minAlpha);
        _phase = Phase.FadeIn;
        _timer = 0f;

        _visualBaseLocalScale = _visualRT.localScale;
    }

    private void Update()
    {
        // 1) 1) 階層が不均一にスケーリングされている場合、歪みを避けるために逆スケーリング
        if (compensateNonUniformScale)
            ApplyCounterScale();

        // 2) 回転（スケールなし）
        // 長時間の起動で累積的なフローティングエラーを回避するためlocalEulerAngles を使用
        float z = _visualRT.localEulerAngles.z;
        z += rotationSpeed * Time.unscaledDeltaTime;
        _visualRT.localEulerAngles = new Vector3(0f, 0f, z);

        // 3) 3) フェードループ（スケールなし）
        _timer += Time.unscaledDeltaTime;

        switch (_phase)
        {
            case Phase.FadeIn:
                Fade(minAlpha, maxAlpha, fadeInTime, Phase.HoldVisible);
                break;

            case Phase.HoldVisible:
                if (_timer >= visibleHoldTime)
                    NextPhase(Phase.FadeOut);
                break;

            case Phase.FadeOut:
                Fade(maxAlpha, minAlpha, fadeOutTime, Phase.HoldInvisible);
                break;

            case Phase.HoldInvisible:
                if (_timer >= invisibleHoldTime)
                    NextPhase(Phase.FadeIn);
                break;
        }
    }

    /// <summary>
　　/// Image を格納し、回転する子の「Visual」を作成/確保します。
    /// </summary>
    private void EnsureVisualChild()
    {
 　     Image selfImage = GetComponent<Image>();
        RectTransform selfRT = GetComponent<RectTransform>();

        // 既に子 Visual が存在する場合は、それを使用します。
        Transform visual = transform.Find("Visual");
        if (visual != null)
        {
            _visualRT = visual as RectTransform;
            _visualImage = visual.GetComponent<Image>();
            return;
        }

        // 子 Visual を作成
        GameObject go = new GameObject("Visual", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(transform, false);

        _visualRT = go.GetComponent<RectTransform>();
        _visualImage = go.GetComponent<Image>();

        // Match parent rect (stretch)
        _visualRT.anchorMin = Vector2.zero;
        _visualRT.anchorMax = Vector2.one;
        _visualRT.anchoredPosition = Vector2.zero;
        _visualRT.sizeDelta = Vector2.zero;
        _visualRT.localRotation = Quaternion.identity;
        _visualRT.localScale = Vector3.one;

        // 親矩形に合わせる（伸縮）
        if (selfImage != null)
        {
            _visualImage.sprite = selfImage.sprite;
            _visualImage.type = selfImage.type;
            _visualImage.preserveAspect = selfImage.preserveAspect;
            _visualImage.material = selfImage.material;
            _visualImage.color = selfImage.color;
            _visualImage.raycastTarget = false; // loading decoration: do not block clicks

            // Disable original to avoid double rendering
            selfImage.enabled = false;
        }
        else
        {
            // If user didn't place Image here, they must set sprite on Visual manually.
            _visualImage.raycastTarget = false;
        }
    }

    /// <summary>
    /// Compensate for non-uniform scale in the parent chain.
    /// If lossyScale.x != lossyScale.y, rotating the child can look "sheared".
    /// We counter this by scaling the rotating visual so that final x/y scale matches.
    /// </summary>
    private void ApplyCounterScale()
    {
        // Parent world scale (includes all ancestors)
        Vector3 world = transform.lossyScale;

        // If already uniform, do nothing.
        if (Mathf.Approximately(world.x, world.y) || world.x == 0f || world.y == 0f)
        {
            _visualRT.localScale = _visualBaseLocalScale;
            return;
        }

        // We want finalScaleX == finalScaleY for the visual.
        // finalScale = parentWorldScale * visualLocalScale (approximately)
        // Choose visualLocalScale.x so that:
        //   world.x * v.x == world.y * v.y
        // Keep v.y = 1 and solve:
        //   v.x = world.y / world.x
        float vx = world.y / world.x;

        // Apply on top of the base scale (so your intentional scaling remains)
        Vector3 s = _visualBaseLocalScale;
        s.x *= vx;
        _visualRT.localScale = s;
    }

    private void Fade(float from, float to, float duration, Phase next)
    {
        if (duration <= 0f)
        {
            SetAlpha(to);
            NextPhase(next);
            return;
        }

        float t = Mathf.Clamp01(_timer / duration);
        float a = Mathf.Lerp(from, to, t);
        SetAlpha(a);

        if (t >= 1f)
            NextPhase(next);
    }

    private void NextPhase(Phase next)
    {
        _phase = next;
        _timer = 0f;
    }

    private void SetAlpha(float a)
    {
        if (_visualImage == null) return;

        Color c = _visualImage.color;
        c.a = Mathf.Clamp01(a);
        _visualImage.color = c;
    }
}
