using System;
using UnityEngine;

public class GlobalLightManager : MonoBehaviour
{
    public static GlobalLightManager Instance;

    public Light sunLight;
    public float darkIntensity = 0.2f;
    public float brightIntensity = 1.2f;

    public Material nightSkybox;
    public Material daySkybox;

    public int totalOrbs = 5;
    public int collectedOrbs = 0;

    public OrbCounterUI orbUI;

    public bool worldIsBright = false;

    public float brightenDuration = 2.5f;

    Coroutine _lerpRoutine;

    public bool CanUseBoat => collectedOrbs >= totalOrbs;

    public event Action<int, int> OnOrbsChanged;
    public event Action OnOrbsCompleted;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        if (sunLight != null)
            sunLight.intensity = darkIntensity;

        if (nightSkybox != null)
        {
            RenderSettings.skybox = nightSkybox;
            DynamicGI.UpdateEnvironment();
        }

        if (orbUI == null)
            orbUI = UnityEngine.Object.FindFirstObjectByType<OrbCounterUI>();

        if (orbUI != null)
            orbUI.UpdateCounter(collectedOrbs, totalOrbs);

        OnOrbsChanged?.Invoke(collectedOrbs, totalOrbs);
    }

    public void AddOrb()
    {
        if (collectedOrbs < totalOrbs)
            collectedOrbs++;

        if (orbUI != null)
            orbUI.UpdateCounter(collectedOrbs, totalOrbs);

        OnOrbsChanged?.Invoke(collectedOrbs, totalOrbs);

        if (!worldIsBright && CanUseBoat)
        {
            MakeWorldBright();

            if (SceneAudio.I != null)
            {
                SceneAudio.I.SFX_WorldBrighten();
                SceneAudio.I.SFX_LevelComplete();
            }

            OnOrbsCompleted?.Invoke();
        }
    }

    void MakeWorldBright()
    {
        worldIsBright = true;

        if (daySkybox != null)
        {
            RenderSettings.skybox = daySkybox;
            DynamicGI.UpdateEnvironment();
        }

        if (sunLight != null)
        {
            if (_lerpRoutine != null)
                StopCoroutine(_lerpRoutine);

            float from = sunLight.intensity;
            float to = brightIntensity;
            _lerpRoutine = StartCoroutine(LerpLight(from, to, brightenDuration));
        }
    }

    System.Collections.IEnumerator LerpLight(float from, float to, float duration)
    {
        if (sunLight == null) yield break;

        if (duration <= 0f)
        {
            sunLight.intensity = to;
            yield break;
        }

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float a = Mathf.Clamp01(t / duration);
            sunLight.intensity = Mathf.Lerp(from, to, a);
            yield return null;
        }

        sunLight.intensity = to;
    }
}
