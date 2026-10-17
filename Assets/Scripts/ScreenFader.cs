using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScreenFader : MonoBehaviour
{
    [Header("Fade Color (Golden)")]
    public Color fadeColor = new Color(1f, 0.96f, 0.85f, 0f);

    [Header("UI")]
    public bool dontDestroyOnLoad = true;

    Canvas _canvas;
    Image _img;
    bool _busy;

    void Awake()
    {
        if (dontDestroyOnLoad)
            DontDestroyOnLoad(gameObject);

        BuildUI();
        SetAlpha(0f);
    }

    void BuildUI()
    {
        if (_canvas != null) return;

        GameObject c = new GameObject("FadeCanvas");
        c.transform.SetParent(transform, false);

        _canvas = c.AddComponent<Canvas>();
        _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _canvas.sortingOrder = 9999;

        c.AddComponent<CanvasScaler>();
        c.AddComponent<GraphicRaycaster>();

        GameObject p = new GameObject("FadePanel");
        p.transform.SetParent(c.transform, false);

        _img = p.AddComponent<Image>();
        _img.color = fadeColor;

        RectTransform rt = _img.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    void SetAlpha(float a)
    {
        if (_img == null) return;
        Color c = _img.color;
        c.a = Mathf.Clamp01(a);
        _img.color = c;
    }

    public void FadeAndLoad(string sceneName, float duration)
    {
        if (_busy) return;
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("ScreenFader: sceneName is empty!");
            return;
        }

        StartCoroutine(FadeLoadRoutine(sceneName, duration));
    }

    System.Collections.IEnumerator FadeLoadRoutine(string sceneName, float duration)
    {
        _busy = true;

        float half = Mathf.Max(0.1f, duration * 0.55f);
        float t = 0f;
        while (t < half)
        {
            t += Time.deltaTime;
            SetAlpha(Mathf.Lerp(0f, 1f, t / half));
            yield return null;
        }
        SetAlpha(1f);

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone)
            yield return null;

        float outDur = Mathf.Max(0.1f, duration * 0.45f);
        t = 0f;
        while (t < outDur)
        {
            t += Time.deltaTime;
            SetAlpha(Mathf.Lerp(1f, 0f, t / outDur));
            yield return null;
        }
        SetAlpha(0f);

        _busy = false;
    }
}
