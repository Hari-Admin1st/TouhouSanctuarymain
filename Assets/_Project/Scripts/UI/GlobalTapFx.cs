using UnityEngine;

public class GlobalTapFx : MonoBehaviour
{
    public static GlobalTapFx Instance { get; private set; }

    [Header("Roots")]
    [SerializeField] private RectTransform fxRoot;
    [SerializeField] private Canvas canvas;

    [Header("FX Prefabs")]
    [SerializeField] private TapFX fxPrefab;   // 好きな FX プレハブ

    [Header("Defaults (FX params)")]
    [SerializeField] private float life = 0.6f;
    [SerializeField] private float spin = 540f;
    [SerializeField] private float startScale = 0.6f;
    [SerializeField] private float endScale = 1.2f;
    [SerializeField] private float minAlpha = 0.16f;
    [SerializeField] private float maxAlpha = 1f;

    private void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // 全シーンで動かす場合は次を有効化
        // DontDestroyOnLoad(gameObject);

        // 安全性チェック
        if (!fxRoot || !canvas || !fxPrefab)
        {
            Debug.LogError("[GlobalTapFx] Missing references", this);
        }
    }

    /// <summary>
    /// 画面座標にエフェクト生成
    /// </summary>
    public void SpawnAt(Vector2 screenPos)
    {
        if (!fxRoot || !fxPrefab || !canvas) return;

        // Screen → UI Local 座標変換
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            fxRoot,
            screenPos,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
            out Vector2 localPos
        );

        // 生成
        TapFX inst = Instantiate(fxPrefab, fxRoot);
        RectTransform rt = inst.transform as RectTransform;
        rt.anchoredPosition = localPos;

        // 好きなFXプレハブに対する 6 つの値を渡す
        inst.Play(life, spin, startScale, endScale, minAlpha, maxAlpha);
    }
}
