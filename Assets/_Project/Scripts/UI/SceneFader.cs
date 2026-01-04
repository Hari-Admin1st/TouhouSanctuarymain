// SceneFader.cs
// -----------------------------------------------------------------------------
// 画面全体の黒フェード制御（ロード画面/シーン切り替え用）
//
// ■ 重要ポイント
//   ・Time.unscaledDeltaTime を使用（ロード中でも止まらない）
//   ・透明度に応じて raycastTarget を自動制御
//     - 透明（alpha≈0）ならクリックを通す
//     - 表示中（alpha>0）ならクリックをブロック
// -----------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(Image))]
public class SceneFader : MonoBehaviour
{
    public AnimationCurve curve = AnimationCurve.EaseInOut(0,0,1,1);
    Image img;
    void Awake(){ img = GetComponent<Image>(); img.raycastTarget = true; }

    public IEnumerator Fade(float from, float to, float dur)
    {
        float t=0f;
        while(t<dur){
            t += Time.unscaledDeltaTime;
            float a = Mathf.Lerp(from, to, curve.Evaluate(Mathf.Clamp01(t/dur)));
            img.color = new Color(0,0,0,a);
            yield return null;
        }
        img.color = new Color(0,0,0,to);
        img.raycastTarget = to > 0.001f; // 透明時はタッチ許可
    }
}
