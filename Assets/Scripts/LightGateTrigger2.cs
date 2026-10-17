using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LightGateTrigger2 : MonoBehaviour
{
    [Header("Scenes")]
    [SerializeField] string nextSceneName = "UpdateRequired";

    [Header("Audio (optional)")]
    [SerializeField] AudioClip gateSfx;
    [Range(0f, 1f)][SerializeField] float gateSfxVolume = 0.9f;

    [Header("Transition")]
    [SerializeField] float fadeDuration = 0.35f;
    [SerializeField] float loadDelay = 0.15f;

    bool _loading;

    void OnTriggerEnter(Collider other)
    {
        if (_loading) return;
        if (!BoatSimpleBoard.playerOnBoat) return;
        if (!other.CompareTag("Player") && other.attachedRigidbody == null) return;

        _loading = true;

        PlayGateSfx();

        StartCoroutine(LoadNextRoutine());
    }

    void PlayGateSfx()
    {
        if (SceneAudio.I != null)
        {
            SceneAudio.I.SFX_PortalActivate();
            return;
        }

        if (AudioManager.I != null && gateSfx != null)
        {
            AudioManager.I.PlayOneShot(gateSfx, gateSfxVolume);
        }
    }

    IEnumerator LoadNextRoutine()
    {
        if (UIRefs.I != null && UIRefs.I.hud != null)
            UIRefs.I.hud.FadeOut(fadeDuration);

        yield return new WaitForSeconds(loadDelay + fadeDuration);

        BoatSimpleBoard.playerOnBoat = false;

        Time.timeScale = 1f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;

        SceneManager.LoadScene(nextSceneName);
    }
}
