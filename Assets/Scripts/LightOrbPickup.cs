using UnityEngine;

public class LightOrbPickup : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (SceneAudio.I != null)
        {
            SceneAudio.I.SFX_OrbPickup();
            SceneAudio.I.SetOrbHum(true);
        }

        if (GlobalLightManager.Instance != null)
            GlobalLightManager.Instance.AddOrb();

        if (UIRefs.I != null && UIRefs.I.hud != null)
            UIRefs.I.hud.AddOrb(1);

        Destroy(gameObject);
    }
}
