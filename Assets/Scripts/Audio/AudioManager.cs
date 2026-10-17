using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager I { get; private set; }

    [Header("Sources")]
    [SerializeField] AudioSource bgmSource;
    [SerializeField] AudioSource sfxSource;

    [Header("Clips")]
    [SerializeField] AudioClip uiClick;

    [Header("Volumes")]
    [Range(0f, 1f)][SerializeField] float musicVolume = 0.35f;
    [Range(0f, 1f)][SerializeField] float uiClickVolume = 0.9f;

    void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }

        I = this;
        DontDestroyOnLoad(gameObject);

        if (bgmSource != null)
        {
            bgmSource.spatialBlend = 0f;
            bgmSource.loop = true;
            bgmSource.playOnAwake = true;
            bgmSource.volume = musicVolume;
            if (!bgmSource.isPlaying) bgmSource.Play();
        }

        if (sfxSource != null)
        {
            sfxSource.spatialBlend = 0f;
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
        }

        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (I == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool isLevel = scene.name.StartsWith("Level_");
        bool isLoading = scene.name == "Loading";

        if (isLevel || isLoading)
        {
            if (bgmSource != null && bgmSource.isPlaying)
                bgmSource.Stop();
        }
        else
        {
            if (bgmSource != null)
            {
                bgmSource.volume = Mathf.Clamp01(musicVolume);
                if (!bgmSource.isPlaying)
                    bgmSource.Play();
            }
        }
    }

    public void PlayUIClick()
    {
        if (sfxSource == null || uiClick == null) return;
        sfxSource.PlayOneShot(uiClick, uiClickVolume);
    }

    public void PlayOneShot(AudioClip clip, float volume = 1f)
    {
        if (sfxSource == null || clip == null) return;
        sfxSource.PlayOneShot(clip, Mathf.Clamp01(volume));
    }

    public void SetMusicVolume(float v)
    {
        musicVolume = Mathf.Clamp01(v);
        if (bgmSource == null) return;
        bgmSource.volume = musicVolume;
    }

    public void SetSfxVolume(float v)
    {
        uiClickVolume = Mathf.Clamp01(v);
    }
}
