using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip mainMenuMusic;
    [SerializeField] private AudioClip gameMusic;

    [SerializeField] private string mainMenuSceneName = "MainMenuScene";
    [SerializeField] private string gameSceneName = "GameScene";

    private const string MusicEnabledKey = "MusicEnabled";

    public bool IsMusicEnabled { get; private set; }

    [SerializeField] private AudioSource uiSoundSource;
    [SerializeField] private AudioClip buttonClickSound;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        if (musicSource == null)
        {
            musicSource = GetComponent<AudioSource>();
        }

        if (musicSource == null)
        {
            Debug.LogError("MusicManager’da AudioSource yo‘q.", this);
            enabled = false;
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        IsMusicEnabled = PlayerPrefs.GetInt(MusicEnabledKey, 1) == 1;
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.mute = !IsMusicEnabled;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    private void PlayMusicForScene(string sceneName)
    {
        AudioClip clipToPlay = null;

        if (sceneName == mainMenuSceneName)
        {
            clipToPlay = mainMenuMusic;
        }
        else if (sceneName == gameSceneName)
        {
            clipToPlay = gameMusic;
        }
        else
        {
            return;
        }

        if (clipToPlay == null)
        {
            Debug.LogError($"“{sceneName}” sahnasi uchun musiqa biriktirilmagan.", this);
            return;
        }

        if (musicSource.clip == clipToPlay && musicSource.isPlaying)
        {
            musicSource.mute = !IsMusicEnabled;
            return;
        }

        musicSource.Stop();
        musicSource.clip = clipToPlay;
        musicSource.loop = true;
        musicSource.mute = !IsMusicEnabled;
        musicSource.Play();
    }

    public void ToggleMusic()
    {
        IsMusicEnabled = !IsMusicEnabled;
        musicSource.mute = !IsMusicEnabled;

        PlayerPrefs.SetInt(MusicEnabledKey, IsMusicEnabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (Instance != this)
        {
            return;
        }

        SceneManager.sceneLoaded -= OnSceneLoaded;
        Instance = null;
    }

    public void PlayButtonSound()
    {
        if (uiSoundSource == null || buttonClickSound == null)
        {
            return;
        }

        uiSoundSource.PlayOneShot(buttonClickSound);
    }
}