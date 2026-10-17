using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using System.Collections;

[RequireComponent(typeof(UIDocument))]
public class SplashController : MonoBehaviour
{
    [Header("Flow")]
    [SerializeField] float autoContinueDelay = 2f;
    [SerializeField] float fadeDuration = 0.25f;

    [Header("Next Scene")]
    [SerializeField] string mainMenuSceneName = "MainMenu";

    UIDocument ui;
    VisualElement root;
    VisualElement fadeOverlay;

    Coroutine autoRoutine;
    bool isTransitioning = false;

    void Awake()
    {
        ui = GetComponent<UIDocument>();
        root = ui.rootVisualElement;

        fadeOverlay = root.Q<VisualElement>("FadeOverlay");

        if (fadeOverlay == null)
            Debug.LogError("FadeOverlay not found. Make sure SplashScreen.uxml has VisualElement name=\"FadeOverlay\".");
    }

    void OnEnable()
    {
        isTransitioning = false;

        fadeOverlay?.RemoveFromClassList("fade-on");
        fadeOverlay?.AddToClassList("fade-off");

        autoRoutine = StartCoroutine(AutoContinue());


    }

    void OnDisable()
    {
        if (autoRoutine != null)
        {
            StopCoroutine(autoRoutine);
            autoRoutine = null;
        }
    }

    IEnumerator AutoContinue()
    {
        yield return new WaitForSeconds(autoContinueDelay);
        TryContinue();
    }

    void Update()
    {
        if (isTransitioning) return;

        if (Input.anyKeyDown)
        {
            TryContinue();
        }
    }

    void TryContinue()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        if (autoRoutine != null)
        {
            StopCoroutine(autoRoutine);
            autoRoutine = null;
        }

        StartCoroutine(FadeAndLoad());
    }

    IEnumerator FadeAndLoad()
    {
        if (fadeOverlay != null)
        {
            fadeOverlay.RemoveFromClassList("fade-off");
            fadeOverlay.AddToClassList("fade-on");
        }

        yield return new WaitForSeconds(fadeDuration);

        if (!string.IsNullOrEmpty(mainMenuSceneName))
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
        else
        {
            Debug.LogError("Main menu scene name is empty.");
        }
    }
}
