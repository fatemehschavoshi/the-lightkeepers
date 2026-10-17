using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public UIDocument doc;
    public VisualTreeAsset menuUxml;

    void Awake()
    {
        if (doc == null)
            doc = GetComponent<UIDocument>();

        ShowMenu();
    }

    void ShowMenu()
    {
        var root = doc.rootVisualElement;
        root.Clear();

        var menu = menuUxml.Instantiate();
        root.Add(menu);

        var btnStart = root.Q<Button>("btnStart");
        var btnSettings = root.Q<Button>("btnSettings");
        var btnQuit = root.Q<Button>("btnQuit");
        var settingsRoot = root.Q<VisualElement>("settingsRoot");
        var btnClose = root.Q<Button>("btnCloseSettings");

        if (settingsRoot != null)
            settingsRoot.style.display = DisplayStyle.None;

        if (btnStart != null)
            btnStart.clicked += () =>
            {
                SceneManager.LoadScene("Level_01_Lightkeepers");
            };

        if (btnSettings != null)
            btnSettings.clicked += () =>
            {
                if (settingsRoot != null)
                    settingsRoot.style.display = DisplayStyle.Flex;
            };

        if (btnClose != null)
            btnClose.clicked += () =>
            {
                if (settingsRoot != null)
                    settingsRoot.style.display = DisplayStyle.None;
            };

        if (btnQuit != null)
            btnQuit.clicked += () =>
            {
                Application.Quit();
            };
    }
}
