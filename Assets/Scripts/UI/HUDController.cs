using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class HUDController : MonoBehaviour
{
    [SerializeField] int totalOrbs = 5;
    [SerializeField] string mainMenuSceneName = "MainMenu";
    [SerializeField] bool pauseLocksTime = true;
    [SerializeField] bool showCursorOnPause = true;
    [SerializeField] bool lockCursorWhenPlaying = false;

    UIDocument doc;
    VisualElement root;

    Label lblOrbs;
    Label lblPrompt;

    Button btnOrbsBox;
    Button btnPauseIcon;

    VisualElement pauseRoot;
    VisualElement pauseMainRoot;
    VisualElement pauseSettingsRoot;

    Button btnResume;
    Button btnPauseSettings;
    Button btnMainMenu;

    Button btnSettingsBack;
    Slider sldMusic;
    Slider sldSfx;

    Label lblMusicPct;
    Label lblSfxPct;

    Button btnPauseClose;

    VisualElement toastRoot;
    Label lblToast;
    IVisualElementScheduledItem toastHideSchedule;

    VisualElement fadeRoot;
    Coroutine fadeRoutine;

    int currentOrbs;
    bool paused;
    bool hooked;

    const string CLS_HIDDEN = "hidden";
    const string CLS_TOAST_SHOW = "toast-show";
    const string CLS_TOAST_HIDE = "toast-hide";
    const string CLS_FADE_ON = "fade-on";
    const string CLS_FADE_OFF = "fade-off";
    const string CLS_SETTINGS_DIM = "settings-dim";

    void Awake()
    {
        doc = GetComponent<UIDocument>();
        if (doc == null) return;

        root = doc.rootVisualElement;

        lblOrbs = root.Q<Label>("lblOrbs");
        lblPrompt = root.Q<Label>("lblPrompt");

        btnOrbsBox = root.Q<Button>("btnOrbsBox");
        btnPauseIcon = root.Q<Button>("btnPauseIcon");

        pauseRoot = root.Q<VisualElement>("pauseRoot");
        pauseMainRoot = root.Q<VisualElement>("pauseMainRoot");
        pauseSettingsRoot = root.Q<VisualElement>("pauseSettingsRoot");

        btnResume = root.Q<Button>("btnResume");
        btnPauseSettings = root.Q<Button>("btnPauseSettings");
        btnMainMenu = root.Q<Button>("btnMainMenu");

        btnSettingsBack = root.Q<Button>("btnSettingsBack");
        sldMusic = root.Q<Slider>("sldMusic");
        sldSfx = root.Q<Slider>("sldSfx");

        lblMusicPct = root.Q<Label>("lblMusicPct");
        lblSfxPct = root.Q<Label>("lblSfxPct");

        btnPauseClose = root.Q<Button>("btnPauseClose");

        toastRoot = root.Q<VisualElement>("toastRoot");
        lblToast = root.Q<Label>("lblToast");

        fadeRoot = root.Q<VisualElement>("fadeRoot");

        if (pauseRoot != null) pauseRoot.AddToClassList(CLS_HIDDEN);

        if (pauseMainRoot != null) pauseMainRoot.style.display = DisplayStyle.Flex;
        if (pauseSettingsRoot != null) pauseSettingsRoot.style.display = DisplayStyle.None;

        if (toastRoot != null)
        {
            toastRoot.RemoveFromClassList(CLS_TOAST_SHOW);
            toastRoot.AddToClassList(CLS_TOAST_HIDE);
        }

        if (fadeRoot != null)
        {
            fadeRoot.RemoveFromClassList(CLS_FADE_ON);
            fadeRoot.AddToClassList(CLS_FADE_OFF);
        }

        HidePrompt();
        UpdateOrbsLabel();

        LoadSettingsFromPrefs();
        RefreshVolumePercents();

        ApplyVolumesNow();
    }

    void OnEnable()
    {
        HookOnce();
        Resume();
    }

    void OnDisable()
    {
        Time.timeScale = 1f;
        UnlockCursor();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!paused) Pause();
            else Resume();
        }
    }

    void ClickSfx()
    {
        if (AudioManager.I != null) AudioManager.I.PlayUIClick();
    }

    void HookOnce()
    {
        if (hooked) return;
        hooked = true;

        if (btnOrbsBox != null) btnOrbsBox.clicked += () => { ClickSfx(); ShowOrbsContextHint(); };
        if (btnPauseIcon != null) btnPauseIcon.clicked += () => { ClickSfx(); TogglePause(); };

        if (btnResume != null) btnResume.clicked += () => { ClickSfx(); Resume(); };
        if (btnMainMenu != null) btnMainMenu.clicked += () => { ClickSfx(); GoMainMenu(); };
        if (btnPauseSettings != null) btnPauseSettings.clicked += () => { ClickSfx(); OpenSettings(); };
        if (btnSettingsBack != null) btnSettingsBack.clicked += () => { ClickSfx(); CloseSettings(); };

        if (btnPauseClose != null) btnPauseClose.clicked += () => { ClickSfx(); Resume(); };

        if (sldMusic != null) sldMusic.RegisterValueChangedCallback(_ => OnVolumesChanged());
        if (sldSfx != null) sldSfx.RegisterValueChangedCallback(_ => OnVolumesChanged());
    }

    void OnVolumesChanged()
    {
        RefreshVolumePercents();
        SaveSettingsToPrefs();

        ApplyVolumesNow();
    }

    void ApplyVolumesNow()
    {
        if (sldMusic != null)
        {
            if (AudioManager.I != null) AudioManager.I.SetMusicVolume(sldMusic.value);

            if (SceneAudio.I != null)
            {
                SceneAudio.I.SetAmbientVolume(sldMusic.value);

            }
        }

        if (sldSfx != null)
        {
            if (AudioManager.I != null) AudioManager.I.SetSfxVolume(sldSfx.value);
        }
    }

    void RefreshVolumePercents()
    {
        if (lblMusicPct != null && sldMusic != null) lblMusicPct.text = ToPercent(sldMusic.value);
        if (lblSfxPct != null && sldSfx != null) lblSfxPct.text = ToPercent(sldSfx.value);
    }

    string ToPercent(float v)
    {
        int p = Mathf.RoundToInt(Mathf.Clamp01(v) * 100f);
        return p.ToString() + "%";
    }

    void ShowOrbsContextHint()
    {
        string msg;

        if (currentOrbs <= 0)
            msg = "Find and collect Light Orbs. Follow the glow to progress.";
        else if (currentOrbs == 1)
            msg = "Nice start. Keep exploring; the next orb is usually nearby.";
        else if (currentOrbs < totalOrbs / 2)
            msg = "Good progress. Check corners and hidden paths for orbs.";
        else if (currentOrbs < totalOrbs - 1)
            msg = "Almost there. Look for brighter areas and elevated spots.";
        else if (currentOrbs == totalOrbs - 1)
            msg = "One more orb left. Retrace your steps and scan the edges.";
        else
            msg = "Nice! You brought life back to this world.\nNow go to the boat, press E to board, and head to the next stage.";

        ShowToast(msg, 4.2f);
    }

    void TogglePause()
    {
        if (!paused) Pause();
        else Resume();
    }

    void Pause()
    {
        if (paused) return;
        paused = true;

        if (pauseLocksTime) Time.timeScale = 0f;

        if (pauseRoot != null)
        {
            pauseRoot.RemoveFromClassList(CLS_HIDDEN);
            pauseRoot.RemoveFromClassList(CLS_SETTINGS_DIM);
            if (pauseMainRoot != null) pauseMainRoot.style.display = DisplayStyle.Flex;
            if (pauseSettingsRoot != null) pauseSettingsRoot.style.display = DisplayStyle.None;
        }

        if (showCursorOnPause) UnlockCursor();
        FadeOut(0.18f);
    }

    void Resume()
    {
        paused = false;

        if (pauseLocksTime) Time.timeScale = 1f;

        if (pauseRoot != null)
        {
            pauseRoot.AddToClassList(CLS_HIDDEN);
            pauseRoot.RemoveFromClassList(CLS_SETTINGS_DIM);
        }

        if (lockCursorWhenPlaying) LockCursor();
        else UnlockCursor();

        FadeIn(0.18f);
    }

    void GoMainMenu()
    {
        Time.timeScale = 1f;
        UnlockCursor();
        SceneManager.LoadScene(mainMenuSceneName);
    }

    void OpenSettings()
    {
        if (pauseRoot != null) pauseRoot.AddToClassList(CLS_SETTINGS_DIM);
        if (pauseMainRoot != null) pauseMainRoot.style.display = DisplayStyle.None;
        if (pauseSettingsRoot != null) pauseSettingsRoot.style.display = DisplayStyle.Flex;
        RefreshVolumePercents();
        ShowToast("Settings opened");
    }

    void CloseSettings()
    {
        if (pauseRoot != null) pauseRoot.RemoveFromClassList(CLS_SETTINGS_DIM);
        if (pauseSettingsRoot != null) pauseSettingsRoot.style.display = DisplayStyle.None;
        if (pauseMainRoot != null) pauseMainRoot.style.display = DisplayStyle.Flex;
        ShowToast("Back");
    }

    void UpdateOrbsLabel()
    {
        if (lblOrbs == null) return;
        lblOrbs.text = "Light Orbs: " + currentOrbs.ToString() + "/" + totalOrbs.ToString();
    }

    public void SetOrbs(int current)
    {
        currentOrbs = Mathf.Clamp(current, 0, totalOrbs);
        UpdateOrbsLabel();
    }

    public void AddOrb(int amount = 1)
    {
        currentOrbs = Mathf.Clamp(currentOrbs + amount, 0, totalOrbs);
        UpdateOrbsLabel();

        if (currentOrbs >= totalOrbs)
        {
            ShowToast("Nice! You brought life back to this world.\nNow go to the boat, press E to board, and head to the next stage.", 6f);
        }
        else
        {
            ShowToast("Orb collected " + currentOrbs.ToString() + "/" + totalOrbs.ToString());
        }
    }

    public void ShowPrompt(string text)
    {
        if (lblPrompt == null) return;
        lblPrompt.text = text;
        lblPrompt.RemoveFromClassList(CLS_HIDDEN);
    }

    public void HidePrompt()
    {
        if (lblPrompt == null) return;
        lblPrompt.AddToClassList(CLS_HIDDEN);
    }

    public void ShowToast(string text, float duration = 1.6f)
    {
        if (toastRoot == null || lblToast == null) return;

        lblToast.text = text;

        toastRoot.RemoveFromClassList(CLS_TOAST_HIDE);
        toastRoot.AddToClassList(CLS_TOAST_SHOW);

        toastHideSchedule?.Pause();
        toastHideSchedule = toastRoot.schedule.Execute(() =>
        {
            toastRoot.RemoveFromClassList(CLS_TOAST_SHOW);
            toastRoot.AddToClassList(CLS_TOAST_HIDE);
        }).StartingIn((long)(duration * 1000f));
    }

    public void FadeOut(float duration)
    {
        if (fadeRoot == null) return;
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeTo(true, duration));
    }

    public void FadeIn(float duration)
    {
        if (fadeRoot == null) return;
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeTo(false, duration));
    }

    IEnumerator FadeTo(bool on, float duration)
    {
        if (duration <= 0.001f)
        {
            SetFadeClass(on);
            yield break;
        }

        fadeRoot.style.transitionDuration = new List<TimeValue> { new TimeValue(duration, TimeUnit.Second) };
        SetFadeClass(on);
        yield return null;
        yield return null;
    }

    void SetFadeClass(bool on)
    {
        if (fadeRoot == null) return;

        if (on)
        {
            fadeRoot.RemoveFromClassList(CLS_FADE_OFF);
            fadeRoot.AddToClassList(CLS_FADE_ON);
        }
        else
        {
            fadeRoot.RemoveFromClassList(CLS_FADE_ON);
            fadeRoot.AddToClassList(CLS_FADE_OFF);
        }
    }

    void LockCursor()
    {
        UnityEngine.Cursor.visible = false;
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
    }

    void UnlockCursor()
    {
        UnityEngine.Cursor.visible = true;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
    }

    void LoadSettingsFromPrefs()
    {
        float music = PlayerPrefs.GetFloat("ui_music", 0.8f);
        float sfx = PlayerPrefs.GetFloat("ui_sfx", 0.8f);

        if (sldMusic != null) sldMusic.value = music;
        if (sldSfx != null) sldSfx.value = sfx;

        RefreshVolumePercents();
    }

    void SaveSettingsToPrefs()
    {
        if (sldMusic != null) PlayerPrefs.SetFloat("ui_music", sldMusic.value);
        if (sldSfx != null) PlayerPrefs.SetFloat("ui_sfx", sldSfx.value);
        PlayerPrefs.Save();
    }
}
