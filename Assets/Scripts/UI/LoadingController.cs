using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class LoadingController : MonoBehaviour
{
    [SerializeField] string defaultNextScene = "Level_01_Lightkeepers";

    [SerializeField] float uiFillTime = 5.5f;
    [SerializeField] float uiSmoothSpeed = 0.85f;

    [SerializeField] int fadeAtPercent = 99;
    [SerializeField] float endFadeTime = 0.28f;

    [SerializeField] float show100HoldTime = 0.12f;

    UIDocument doc;
    VisualElement root;

    Label progressLabel;
    VisualElement progressBarFill;
    VisualElement fadeRoot;

    const string KeyNextScene = "tlk_next_scene";
    const string CLS_FADE_ON = "fade-on";
    const string CLS_FADE_OFF = "fade-off";

    float shown01;
    bool fadeStarted;
    float fadeT;

    bool showing100;
    float holdT;

    void Awake()
    {
        doc = GetComponent<UIDocument>();
        if (doc == null) return;

        root = doc.rootVisualElement;
        progressLabel = root.Q<Label>("progressLabel");
        progressBarFill = root.Q<VisualElement>("progressBarFill");
        fadeRoot = root.Q<VisualElement>("fadeRoot");

        if (fadeRoot != null)
        {
            fadeRoot.RemoveFromClassList(CLS_FADE_ON);
            fadeRoot.AddToClassList(CLS_FADE_OFF);
        }

        shown01 = 0f;
        fadeStarted = false;
        fadeT = 0f;

        showing100 = false;
        holdT = 0f;
    }

    void Start()
    {
        Time.timeScale = 1f;

        string next = PlayerPrefs.GetString(KeyNextScene, defaultNextScene);
        if (string.IsNullOrEmpty(next)) next = defaultNextScene;

        StartCoroutine(LoadRoutine(next));
    }

    IEnumerator LoadRoutine(string sceneName)
    {
        float t = 0f;

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        op.allowSceneActivation = false;

        while (!op.isDone)
        {
            float dt = Time.unscaledDeltaTime;
            t += dt;

            bool sceneReady = op.progress >= 0.9f;

            if (!showing100)
            {
                float uiTarget01 = Mathf.Clamp01(t / Mathf.Max(0.01f, uiFillTime));
                uiTarget01 = Mathf.Min(uiTarget01, 0.99f);

                shown01 = Mathf.Lerp(shown01, uiTarget01, 1f - Mathf.Exp(-uiSmoothSpeed * 10f * dt));

                int pct = Mathf.Clamp(Mathf.RoundToInt(shown01 * 100f), 1, 99);

                if (!fadeStarted && pct >= fadeAtPercent)
                {
                    fadeStarted = true;
                    fadeT = 0f;

                    if (fadeRoot != null)
                    {
                        fadeRoot.RemoveFromClassList(CLS_FADE_OFF);
                        fadeRoot.AddToClassList(CLS_FADE_ON);
                    }
                }

                if (progressLabel != null) progressLabel.text = "Loading... " + pct.ToString() + "%";
                if (progressBarFill != null) progressBarFill.style.width = new Length(pct, LengthUnit.Percent);

                if (fadeStarted)
                {
                    fadeT += dt;

                    if (fadeT >= endFadeTime && sceneReady)
                    {
                        showing100 = true;
                        holdT = 0f;

                        if (progressLabel != null) progressLabel.text = "Loading... 100%";
                        if (progressBarFill != null) progressBarFill.style.width = new Length(100, LengthUnit.Percent);
                    }
                }
            }
            else
            {
                holdT += dt;

                if (progressLabel != null) progressLabel.text = "Loading... 100%";
                if (progressBarFill != null) progressBarFill.style.width = new Length(100, LengthUnit.Percent);

                if (holdT >= show100HoldTime && sceneReady)
                    op.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
