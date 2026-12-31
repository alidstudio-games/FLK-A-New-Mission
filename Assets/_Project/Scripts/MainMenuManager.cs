using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("Music")]
    [SerializeField] private RawImage musicOnImage;
    [SerializeField] private RawImage musicOffImage;
    private MusicManager musicManager;

    [Header("Level")]
    [SerializeField] private TextMeshProUGUI currentLVText;

    private const string CurrentLevelKey = "CurrentLevel";

    private void OnEnable()
    {
        if (TryGetMusicManager())
        {
            UpdateMusicImages(musicManager.IsMusicEnabled);
        }

        if (currentLVText != null)
        {
            int currentLevel = Mathf.Max(
                1,
                PlayerPrefs.GetInt(CurrentLevelKey, 1)
            );

            currentLVText.text = currentLevel.ToString();
        }
    }

    private bool TryGetMusicManager()
    {
        musicManager = MusicManager.Instance;
        return musicManager != null;
    }

    public void PlayButton()
    {
        PlayUIButtonSound();

        int currentLevel = Mathf.Max(
            1,
            PlayerPrefs.GetInt(CurrentLevelKey, 1)
        );

        EnemySpawner.PrepareRetry(currentLevel);
        Time.timeScale = 1f;

        SceneManager.LoadScene("GameScene");
    }

    public void ExitButton()
    {
        PlayUIButtonSound();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void MusicOnOffButton()
    {
        PlayUIButtonSound();

        if (!TryGetMusicManager())
        {
            Debug.LogError("MusicManager topilmadi.", this);
            return;
        }

        musicManager.ToggleMusic();
        UpdateMusicImages(musicManager.IsMusicEnabled);
    }

    private void UpdateMusicImages(bool isMusicEnabled)
    {
        if (musicOnImage != null)
        {
            musicOnImage.gameObject.SetActive(isMusicEnabled);
        }

        if (musicOffImage != null)
        {
            musicOffImage.gameObject.SetActive(!isMusicEnabled);
        }
    }

    private void PlayUIButtonSound()
    {
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayButtonSound();
        }
    }
}