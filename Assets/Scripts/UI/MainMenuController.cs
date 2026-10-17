using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class MainMenuController : MonoBehaviour
{
    [Header("Scenes")]
    [SerializeField] string loadingSceneName = "Loading";
    [SerializeField] string levelSceneName = "Level_01_Lightkeepers";

    [Header("Intro Animation")]
    [SerializeField] float introDelay = 0.05f;

    UIDocument doc;
    VisualElement root;

    VisualElement menuCard;

    Button btnStart;
    Button btnSettings;
    Button btnQuit;

    Button iconGift;
    Button iconGear;
    Button iconShop;
    Button iconInfo;
    Button iconHelp;

    VisualElement settingsRoot;
    VisualElement settingsPopup;
    Button btnCloseSettings;

    Slider sldVolume;
    Label lblVolumeValue;

    DropdownField ddlQuality;
    Button btnApplySettings;

    VisualElement connRoot;
    VisualElement connPopup;
    Button btnCloseConn;
    Button btnConnOk;
    Label lblConnTitle;
    Label lblConnMsg;

    VisualElement fadeRoot;

    const string KeyVolume = "tlk_volume";
    const string KeyQuality = "tlk_quality";
    const string KeyNextScene = "tlk_next_scene";

    const string CLS_HIDDEN = "hidden";
    const string CLS_MENU_FROM = "menu-enter-from";
    const string CLS_MENU_TO = "menu-enter-to";
    const string CLS_FADE_ON = "fade-on";
    const string CLS_FADE_OFF = "fade-off";

    bool eventsHooked;

    void Awake()
    {
        doc = GetComponent<UIDocument>();
        root = doc != null ? doc.rootVisualElement : null;
        if (root == null) return;

        ForceCursorForMenu();

        menuCard = root.Q<VisualElement>("MenuCard");

        btnStart = root.Q<Button>("btnStart");
        btnSettings = root.Q<Button>("btnSettings");
        btnQuit = root.Q<Button>("btnQuit");

        iconGift = root.Q<Button>("iconGift");
        iconGear = root.Q<Button>("iconGear");
        iconShop = root.Q<Button>("iconShop");
        iconInfo = root.Q<Button>("iconInfo");
        iconHelp = root.Q<Button>("iconHelp");

        settingsRoot = root.Q<VisualElement>("settingsRoot");
        settingsPopup = root.Q<VisualElement>("settingsPopup");
        btnCloseSettings = root.Q<Button>("btnCloseSettings");

        sldVolume = root.Q<Slider>("sldVolume");
        lblVolumeValue = root.Q<Label>("lblVolumeValue");

        ddlQuality = root.Q<DropdownField>("ddlQuality");
        btnApplySettings = root.Q<Button>("btnApplySettings");

        connRoot = root.Q<VisualElement>("connRoot");
        connPopup = root.Q<VisualElement>("connPopup");
        btnCloseConn = root.Q<Button>("btnCloseConn");
        btnConnOk = root.Q<Button>("btnConnOk");
        lblConnTitle = root.Q<Label>("lblConnTitle");
        lblConnMsg = root.Q<Label>("lblConnMsg");

        fadeRoot = root.Q<VisualElement>("fadeRoot");

        root.pickingMode = PickingMode.Position;
        if (menuCard != null) menuCard.pickingMode = PickingMode.Position;

        SetupFade();
        HideSettingsInstant();
        HideConnectionInstant();
    }

    void OnEnable()
    {
        ForceCursorForMenu();
    }

    void Start()
    {
        if (root == null) return;

        ForceCursorForMenu();

        float vol = PlayerPrefs.GetFloat(KeyVolume, 0.8f);
        int q = PlayerPrefs.GetInt(KeyQuality, QualitySettings.GetQualityLevel());

        ApplyVolume(vol, false);
        if (sldVolume != null) sldVolume.value = vol;
        UpdateVolumeLabel(vol);

        SetupQualityDropdown(q);

        HookEventsOnce();
        PlayIntroOnce();
    }

    void ForceCursorForMenu()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
        Time.timeScale = 1f;
    }

    void SetupFade()
    {
        if (fadeRoot == null) return;
        fadeRoot.pickingMode = PickingMode.Ignore;
        fadeRoot.EnableInClassList(CLS_FADE_ON, false);
        fadeRoot.EnableInClassList(CLS_FADE_OFF, true);
    }

    void SetFade(bool on, bool blockClicks)
    {
        if (fadeRoot == null) return;

        fadeRoot.EnableInClassList(CLS_FADE_ON, on);
        fadeRoot.EnableInClassList(CLS_FADE_OFF, !on);
        fadeRoot.pickingMode = blockClicks ? PickingMode.Position : PickingMode.Ignore;
    }

    void PlayIntroOnce()
    {
        if (menuCard == null) return;

        menuCard.RemoveFromClassList(CLS_MENU_TO);
        menuCard.AddToClassList(CLS_MENU_FROM);

        menuCard.schedule.Execute(() =>
        {
            menuCard.RemoveFromClassList(CLS_MENU_FROM);
            menuCard.AddToClassList(CLS_MENU_TO);
        }).StartingIn(Mathf.RoundToInt(introDelay * 1000f));
    }

    void HookEventsOnce()
    {
        if (eventsHooked) return;
        eventsHooked = true;

        HookButton(btnStart, OnStartClicked);
        HookButton(btnSettings, ShowSettings);
        HookButton(btnQuit, OnQuitClicked);

        HookButton(iconGear, ShowSettings);

        HookButton(iconGift, ShowNoInternet);
        HookButton(iconShop, ShowNoInternet);
        HookButton(iconInfo, ShowNoInternet);
        HookButton(iconHelp, ShowNoInternet);

        HookButton(btnCloseSettings, HideSettings);
        HookButton(btnApplySettings, ApplyAndCloseSettings);

        HookButton(btnCloseConn, HideConnection);
        HookButton(btnConnOk, HideConnection);

        if (sldVolume != null)
            sldVolume.RegisterValueChangedCallback(evt => ApplyVolume(evt.newValue, true));

        if (ddlQuality != null)
        {
            ddlQuality.RegisterValueChangedCallback(evt =>
            {
                int idx = ddlQuality.choices.IndexOf(evt.newValue);
                if (idx < 0) idx = QualitySettings.GetQualityLevel();
                ApplyQuality(idx, true);
            });
        }
    }

    void ClickSfx()
    {
        if (AudioManager.I != null) AudioManager.I.PlayUIClick();
    }

    void HookButton(Button b, System.Action action)
    {
        if (b == null) return;
        b.focusable = true;
        b.pickingMode = PickingMode.Position;
        b.clicked += () => { ClickSfx(); action(); };
    }

    void OnStartClicked()
    {
        ForceCursorForMenu();

        PlayerPrefs.SetString(KeyNextScene, levelSceneName);
        PlayerPrefs.Save();

        if (!Application.CanStreamedLevelBeLoaded(loadingSceneName)) return;
        SceneManager.LoadScene(loadingSceneName);
    }

    void OnQuitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void ShowSettings()
    {
        ForceCursorForMenu();
        HideConnectionInstant();

        if (settingsRoot == null) return;

        settingsRoot.RemoveFromClassList(CLS_HIDDEN);
        settingsRoot.style.display = DisplayStyle.Flex;
        settingsRoot.pickingMode = PickingMode.Position;

        if (settingsPopup != null)
        {
            settingsPopup.pickingMode = PickingMode.Position;
            settingsPopup.BringToFront();
        }

        SetFade(true, true);
        settingsRoot.BringToFront();
    }

    void HideSettings()
    {
        ForceCursorForMenu();
        if (settingsRoot == null) return;

        settingsRoot.AddToClassList(CLS_HIDDEN);
        settingsRoot.style.display = DisplayStyle.None;
        settingsRoot.pickingMode = PickingMode.Ignore;

        SetFade(false, false);
    }

    void HideSettingsInstant()
    {
        if (settingsRoot == null) return;

        settingsRoot.AddToClassList(CLS_HIDDEN);
        settingsRoot.style.display = DisplayStyle.None;
        settingsRoot.pickingMode = PickingMode.Ignore;
    }

    void ApplyAndCloseSettings()
    {
        HideSettings();
    }

    void ShowConnectionError(string title, string message)
    {
        ForceCursorForMenu();
        HideSettingsInstant();

        if (connRoot == null) return;

        if (lblConnTitle != null) lblConnTitle.text = title;
        if (lblConnMsg != null) lblConnMsg.text = message;

        connRoot.RemoveFromClassList(CLS_HIDDEN);
        connRoot.style.display = DisplayStyle.Flex;
        connRoot.pickingMode = PickingMode.Position;

        if (connPopup != null)
        {
            connPopup.pickingMode = PickingMode.Position;
            connPopup.BringToFront();
        }

        SetFade(true, true);
        connRoot.BringToFront();
    }

    void HideConnection()
    {
        ForceCursorForMenu();
        HideConnectionInstant();
        SetFade(false, false);
    }

    void HideConnectionInstant()
    {
        if (connRoot == null) return;

        connRoot.AddToClassList(CLS_HIDDEN);
        connRoot.style.display = DisplayStyle.None;
        connRoot.pickingMode = PickingMode.Ignore;

        if (connPopup != null)
            connPopup.pickingMode = PickingMode.Ignore;
    }

    void ShowNoInternet()
    {
        ShowConnectionError(
            "Connection Error",
            "Check your internet connection."
        );
    }

    void ApplyVolume(float v, bool save)
    {
        v = Mathf.Clamp01(v);

        if (AudioManager.I != null)
        {
            AudioManager.I.SetMusicVolume(v);
            AudioManager.I.SetSfxVolume(v);
        }

        UpdateVolumeLabel(v);

        if (save)
        {
            PlayerPrefs.SetFloat(KeyVolume, v);
            PlayerPrefs.Save();
        }
    }

    void UpdateVolumeLabel(float v)
    {
        if (lblVolumeValue == null) return;
        int pct = Mathf.RoundToInt(v * 100f);
        lblVolumeValue.text = pct.ToString() + "%";
    }

    void SetupQualityDropdown(int currentIndex)
    {
        if (ddlQuality == null) return;

        ddlQuality.choices = new List<string>(QualitySettings.names);

        if (ddlQuality.choices.Count == 0)
        {
            ddlQuality.choices = new List<string> { "Default" };
            ddlQuality.value = "Default";
            return;
        }

        currentIndex = Mathf.Clamp(currentIndex, 0, ddlQuality.choices.Count - 1);
        ddlQuality.value = ddlQuality.choices[currentIndex];

        ApplyQuality(currentIndex, false);
    }

    void ApplyQuality(int idx, bool save)
    {
        if (QualitySettings.names == null || QualitySettings.names.Length == 0) return;

        idx = Mathf.Clamp(idx, 0, QualitySettings.names.Length - 1);
        QualitySettings.SetQualityLevel(idx, true);

        if (save)
        {
            PlayerPrefs.SetInt(KeyQuality, idx);
            PlayerPrefs.Save();
        }
    }
}
