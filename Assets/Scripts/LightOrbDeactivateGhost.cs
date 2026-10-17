using UnityEngine;

public class LightOrbDeactivateGhost : MonoBehaviour
{
    [SerializeField] GameObject ghostRoot;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (SceneAudio.I != null)
            SceneAudio.I.SFX_EnemyDeath();

        if (ghostRoot != null)
            ghostRoot.SetActive(false);
    }
}
