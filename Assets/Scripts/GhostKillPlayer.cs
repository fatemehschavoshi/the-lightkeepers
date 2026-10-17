using UnityEngine;
using UnityEngine.SceneManagement;

public class GhostKillPlayer : MonoBehaviour
{
    [SerializeField] string playerTag = "Player";
    [SerializeField] float reloadDelay = 0.05f;

    bool reloading;

    void OnTriggerEnter(Collider other)
    {
        if (reloading) return;
        if (!other.CompareTag(playerTag)) return;

        if (SceneAudio.I != null)
        {
            SceneAudio.I.SFX_GhostAttack();
            SceneAudio.I.SFX_FailImpact();
        }

        reloading = true;
        Invoke(nameof(Reload), reloadDelay);
    }

    void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
