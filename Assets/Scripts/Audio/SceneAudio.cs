using UnityEngine;

public class SceneAudio : MonoBehaviour
{
    public static SceneAudio I { get; private set; }

    [Header("Local Loop Sources (optional)")]
    [SerializeField] AudioSource ambientSource;
    [SerializeField] AudioSource ghostLoopSource;
    [SerializeField] AudioSource orbHumSource;

    [Header("Event Clips")]
    [SerializeField] AudioClip portalActivate;
    [SerializeField] AudioClip enemyDeath;
    [SerializeField] AudioClip ghostAttack;
    [SerializeField] AudioClip playerHurt;
    [SerializeField] AudioClip failImpact;
    [SerializeField] AudioClip levelComplete;
    [SerializeField] AudioClip orbPickup;
    [SerializeField] AudioClip worldBrighten;

    [Header("Event Volumes")]
    [Range(0f, 1f)] public float portalVol = 0.9f;
    [Range(0f, 1f)] public float enemyDeathVol = 0.9f;
    [Range(0f, 1f)] public float ghostAttackVol = 0.9f;
    [Range(0f, 1f)] public float playerHurtVol = 0.9f;
    [Range(0f, 1f)] public float failVol = 0.9f;
    [Range(0f, 1f)] public float completeVol = 0.9f;
    [Range(0f, 1f)] public float orbPickupVol = 0.9f;
    [Range(0f, 1f)] public float brightenVol = 0.8f;

    void Awake()
    {
        I = this;

        if (ambientSource != null)
        {
            ambientSource.spatialBlend = 0f;
        }

        Setup3D(ghostLoopSource, 2.5f, 18f);
        Setup3D(orbHumSource, 2.0f, 14f);
    }

    void Setup3D(AudioSource src, float minDist, float maxDist)
    {
        if (src == null) return;
        src.spatialBlend = 1f;
        src.rolloffMode = AudioRolloffMode.Logarithmic;
        src.dopplerLevel = 0f;
        src.minDistance = minDist;
        src.maxDistance = maxDist;
    }

    void PlayEvent(AudioClip clip, float vol)
    {
        if (AudioManager.I != null) AudioManager.I.PlayOneShot(clip, vol);
    }

    public void SFX_PortalActivate() => PlayEvent(portalActivate, portalVol);
    public void SFX_EnemyDeath() => PlayEvent(enemyDeath, enemyDeathVol);
    public void SFX_GhostAttack() => PlayEvent(ghostAttack, ghostAttackVol);
    public void SFX_PlayerHurt() => PlayEvent(playerHurt, playerHurtVol);
    public void SFX_FailImpact() => PlayEvent(failImpact, failVol);
    public void SFX_LevelComplete() => PlayEvent(levelComplete, completeVol);
    public void SFX_OrbPickup() => PlayEvent(orbPickup, orbPickupVol);
    public void SFX_WorldBrighten() => PlayEvent(worldBrighten, brightenVol);

    public void SetGhostLoop(bool on)
    {
        if (ghostLoopSource == null) return;
        if (on)
        {
            if (!ghostLoopSource.isPlaying) ghostLoopSource.Play();
        }
        else
        {
            if (ghostLoopSource.isPlaying) ghostLoopSource.Stop();
        }
    }

    public void SetOrbHum(bool on)
    {
        if (orbHumSource == null) return;
        if (on)
        {
            if (!orbHumSource.isPlaying) orbHumSource.Play();
        }
        else
        {
            if (orbHumSource.isPlaying) orbHumSource.Stop();
        }
    }

    public void SetAmbientVolume(float v)
    {
        if (ambientSource == null) return;
        ambientSource.volume = Mathf.Clamp01(v);
    }

    public void SetLocalLoopsVolume(float v)
    {
        v = Mathf.Clamp01(v);
        if (ghostLoopSource != null) ghostLoopSource.volume = v;
        if (orbHumSource != null) orbHumSource.volume = v;
    }
}
