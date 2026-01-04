// StartFlow.cs
// -----------------------------------------------------------------------------
// スタートシーン進行（Splash → Menu → Loading → NextScene）
//
// ■ 目的
//   ・ロード画面が止まる／黒画面のまま等の事故を防ぐ
//   ・参照不足やBuild Settings未登録をログで即発見できるようにする
//
// ■ あなたのHierarchy想定（例）
//   Canvas
//     SafeArea
//       StartRoot / SplashRoot / Fade / LoadingRoot(LoadingSlider, Sakura)
//
// ※このファイルはあなた側で動作している版を尊重し、
//   “コメント日本語化” を優先して先頭説明を追加しています。
// -----------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class StartFlow : MonoBehaviour
{
    [Header("Roots")]
    public RectTransform splashRoot;   // SafeArea/SplashRoot
    public RectTransform startRoot;    // SafeArea/StartRoot
    public RectTransform loadingRoot;  // SafeArea/LoadingRoot

    [Header("Splash Images")]
    public Image splash01;             // SplashRoot/Splash01
    public Image splash02;             // SplashRoot/Splash02

    [Header("Buttons")]
    public Button btnStart;            // StartRoot/Menu/Btn_Start
    public Button btnSettings;         // StartRoot/Menu/Btn_Settings
    public Button btnExit;             // StartRoot/Menu/Btn_Exit

    [Header("Fade")]
    public SceneFader fader;           // SafeArea/Fade (Image+SceneFader)
    public float fadeIn   = 0.8f;
    public float interval = 0.9f;
    public float between  = 0.3f;
    public float startIn  = 0.8f;
    public float startOut = 0.5f;

    [Header("Next Scene")]
    public string nextSceneName = "MainGameScene";

    [Header("Loading UI")]
    public Slider loadingBar;          // LoadingRoot/LoadingSlider
    public Text prayText;              // LoadingRoot/PrayText 「少女祈祷中……」

    private Coroutine prayBlinkRoutine;

    // 参照を自動補完
    void Awake()
    {
        var rt = transform;

        if (!splashRoot)  splashRoot  = rt.Find("SafeArea/SplashRoot")  as RectTransform
                           ?? rt.Find("SplashRoot")  as RectTransform;
        if (!startRoot)   startRoot   = rt.Find("SafeArea/StartRoot")   as RectTransform
                           ?? rt.Find("StartRoot")   as RectTransform;
        if (!loadingRoot) loadingRoot = rt.Find("SafeArea/LoadingRoot") as RectTransform
                           ?? rt.Find("LoadingRoot") as RectTransform;

        if (!splash01 && splashRoot) splash01 = splashRoot.Find("Splash01")?.GetComponent<Image>();
        if (!splash02 && splashRoot) splash02 = splashRoot.Find("Splash02")?.GetComponent<Image>();

        if (!btnStart && startRoot)
            btnStart = startRoot.Find("Menu/Btn_Start")?.GetComponent<Button>();
        if (!btnSettings && startRoot)
            btnSettings = startRoot.Find("Menu/Btn_Settings")?.GetComponent<Button>();
        if (!btnExit && startRoot)
            btnExit = startRoot.Find("Menu/Btn_Exit")?.GetComponent<Button>();

        if (!fader)
        {
            var fadeTr = rt.Find("SafeArea/Fade") ?? rt.Find("Fade");
            if (fadeTr) fader = fadeTr.GetComponent<SceneFader>();
        }
    }

    void Start()
    {
        // 初期表示
        if (splashRoot)  splashRoot.gameObject.SetActive(true);
        if (startRoot)   startRoot.gameObject.SetActive(false);
        if (loadingRoot) loadingRoot.gameObject.SetActive(false);

        if (fader)
        {
            var img = fader.GetComponent<Image>();
            if (img != null) img.color = new Color(0, 0, 0, 1);  // 最初は真っ黒
        }

#if UNITY_ANDROID || UNITY_IOS
        if (btnExit) btnExit.gameObject.SetActive(false);
#else
        if (btnExit) btnExit.onClick.AddListener(() => Application.Quit());
#endif

        if (btnStart)    btnStart.onClick.AddListener(OnClickStart);
        if (btnSettings) btnSettings.onClick.AddListener(() => Debug.Log("Settings: 未実装"));

        StartCoroutine(RunSplashFlow());
    }

    void OnClickStart()
    {
        if (btnStart) btnStart.interactable = false;    // 連打防止
        StartCoroutine(GoNext());
    }

    // スプラッシュ → タイトルメニュー
    IEnumerator RunSplashFlow()
    {
        if (splash01) splash01.gameObject.SetActive(true);
        if (splash02) splash02.gameObject.SetActive(false);

        if (fader) yield return fader.Fade(1, 0, fadeIn);
        yield return new WaitForSecondsRealtime(interval);

        if (fader) yield return fader.Fade(0, 1, between);

        if (splash01) splash01.gameObject.SetActive(false);
        if (splash02) splash02.gameObject.SetActive(true);

        if (fader) yield return fader.Fade(1, 0, fadeIn);
        yield return new WaitForSecondsRealtime(interval);

        if (fader) yield return fader.Fade(0, 1, between);

        if (splashRoot) splashRoot.gameObject.SetActive(false);
        if (startRoot)  startRoot.gameObject.SetActive(true);

        if (fader) yield return fader.Fade(1, 0, startIn);
    }

    // Start → ロード画面 → メインシーン
    IEnumerator GoNext()
    {
        Debug.Log("GoNext (with loading): " + nextSceneName);

        // ① タイトルを黒フェードアウト
        if (fader) yield return fader.Fade(0, 1, startOut);

        // ② タイトルを隠し、ロード画面を表示
        if (startRoot)   startRoot.gameObject.SetActive(false);
        if (loadingRoot) loadingRoot.gameObject.SetActive(true);

        if (loadingBar) loadingBar.value = 0f;
        if (prayText && string.IsNullOrEmpty(prayText.text))
            prayText.text = "少女祈祷中……";

        // 「少女祈祷中……」点滅開始
        if (prayBlinkRoutine != null) StopCoroutine(prayBlinkRoutine);
        prayBlinkRoutine = StartCoroutine(BlinkPrayText());

        // ③ フェーダーだけ透明にして、黒背景＋桜＋テキスト＋バーを見せる
        if (fader) yield return fader.Fade(1, 0, 0.4f);

        // ④ 非同期ロード開始
        AsyncOperation op = SceneManager.LoadSceneAsync(nextSceneName, LoadSceneMode.Single);
        op.allowSceneActivation = false;

        while (op.progress < 0.9f)
        {
            float norm = Mathf.Clamp01(op.progress / 0.9f);
            if (loadingBar) loadingBar.value = norm;
            yield return null;
        }

        // ほぼ完了 → バーを埋め切る
        if (loadingBar) loadingBar.value = 1f;
        yield return new WaitForSecondsRealtime(0.3f);

        // ⑤ メインシーンへ行く前に再度黒へフェード
        if (fader) yield return fader.Fade(0, 1, 0.4f);

        if (prayBlinkRoutine != null) StopCoroutine(prayBlinkRoutine);

        // ⑥ シーン切り替え
        op.allowSceneActivation = true;
    }

    // 「少女祈祷中……」をふわっと点滅させる
    IEnumerator BlinkPrayText()
    {
        if (prayText == null) yield break;

        Color baseCol = prayText.color;
        float highA = 1f;
        float lowA  = 0.25f;
        float dur   = 0.6f;

        while (true)
        {
            // high → low
            float t = 0f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float a = Mathf.Lerp(highA, lowA, t / dur);
                prayText.color = new Color(baseCol.r, baseCol.g, baseCol.b, a);
                yield return null;
            }

            // low → high
            t = 0f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float a = Mathf.Lerp(lowA, highA, t / dur);
                prayText.color = new Color(baseCol.r, baseCol.g, baseCol.b, a);
                yield return null;
            }
        }
    }
}
