using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class UpdateRequiredScreenController : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Download Link (optional)")]
    [SerializeField] private string downloadUrl = "";

    private UIDocument _doc;
    private VisualElement _root;

    private Button _btnDownload;
    private Button _btnMainMenu;
    private Button _btnClose;

    void ClickSfx()
    {
        if (AudioManager.I != null)
            AudioManager.I.PlayUIClick();
    }

    private void Awake()
    {
        _doc = GetComponent<UIDocument>();
        _root = _doc.rootVisualElement;

        _btnDownload = _root.Q<Button>("btnDownload");
        _btnMainMenu = _root.Q<Button>("btnMainMenu");
        _btnClose = _root.Q<Button>("btnClose");

        if (_btnMainMenu != null)
            _btnMainMenu.clicked += () => { ClickSfx(); GoMainMenu(); };

        if (_btnClose != null)
            _btnClose.clicked += () => { ClickSfx(); GoMainMenu(); };

        SetupDownloadButton();
    }

    private void SetupDownloadButton()
    {
        if (_btnDownload == null) return;

        _btnDownload.text = "Download Update";

        if (string.IsNullOrWhiteSpace(downloadUrl))
        {
            _btnDownload.SetEnabled(false);
            _btnDownload.tooltip = "Download is not available in this build.";
            return;
        }

        _btnDownload.SetEnabled(true);
        _btnDownload.clicked += () =>
        {
            ClickSfx();
            Application.OpenURL(downloadUrl);
        };
    }

    private void GoMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
