using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject commandsPanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;

    [SerializeField] private GameObject levelUpPanel;
    [SerializeField] private TextMeshProUGUI levelUpLevelTxt;
    [SerializeField] private EnemySpawner enemySpawner;

    [SerializeField] private TextMeshProUGUI defeatedEnemiesTxt;
    [SerializeField] private TextMeshProUGUI spawnedEnemiesTxt;
    [SerializeField] private TextMeshProUGUI levelTxt;

    [SerializeField] private TextMeshProUGUI HPCountTxt;
    [SerializeField] private Health playerHealth;

    [SerializeField] private TextMeshProUGUI GOP_LV_txt;
    [SerializeField] private TextMeshProUGUI GOP_DefeatedEnemies_txt;
    [SerializeField] private TextMeshProUGUI GOP_RemeaningEnemies_txt;

    private int currentLevel;
    private int currentDefeatedEnemiesCount;
    private int currentSpawnedEnemiesCount;

    public bool isPaused = false;

    public bool isGameOver = false;

    private void OnEnable()
    {
        commandsPanel.SetActive(false);
        gameOverPanel.SetActive(false);
        levelUpPanel.SetActive(false);
        victoryPanel.SetActive(false);

        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += ManagePlayerHealthCount;
        }
    }

    private void Start()
    {
        if (playerHealth != null)
        {
            ManagePlayerHealthCount(playerHealth.CurrentHealth);
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= ManagePlayerHealthCount;
        }
    }

    private void ManagePlayerHealthCount(float currentHealth)
    {
        if (HPCountTxt != null)
        {
            HPCountTxt.text = currentHealth.ToString("0");
        }
    }

    public void ManageDefeatedEnemiesCount(int count)
    {
        currentDefeatedEnemiesCount = count;
        defeatedEnemiesTxt.text = count.ToString();
    }

    public void ManageSpawnedEnemiesCount(int count)
    {
        currentSpawnedEnemiesCount = count;
        spawnedEnemiesTxt.text = count.ToString();
    }

    public void ManageLevelCount(int level)
    {
        currentLevel = level;
        levelTxt.text = level.ToString();
    }
    public void OpenCommandsPanel()
    {
        PlayUIButtonSound();

        isPaused = true;
        Time.timeScale = 0;
        commandsPanel.SetActive(true);
    }

    public void ContinueButton()
    {
        PlayUIButtonSound();

        isPaused = false;
        Time.timeScale = 1;
        commandsPanel.SetActive(false);
    }

    public void PassToMainMenu()
    {
        PlayUIButtonSound();

        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenuScene");
    }

    public void TryAgain()
    {
        PlayUIButtonSound();

        EnemySpawner.PrepareRetry(currentLevel);
        isPaused = false;
        isGameOver = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LevelUpContinueButton()
    {
        PlayUIButtonSound();

        levelUpPanel.SetActive(false);
        isPaused = false;
        Time.timeScale = 1f;
        enemySpawner.ContinueToNextLevel();
    }

    public void RestartFromLevelOne()
    {
        PlayUIButtonSound();

        EnemySpawner.PrepareRetry(1);
        isGameOver = false;
        isPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ShowLevelUpPanel(int nextLevel)
    {
        levelUpLevelTxt.text = nextLevel.ToString();

        isPaused = true;
        Time.timeScale = 0f;

        levelUpPanel.SetActive(true);
    }

    public void ShowVictoryPanel()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;
        isPaused = true;
        Time.timeScale = 0f;

        victoryPanel.SetActive(true);
    }

    public void HandlePlayerDeath()
    {
        if (isGameOver) return;

        isGameOver = true;
        isPaused = true;
        Time.timeScale = 0f;

        ShowGameOverPanel();
    }

    private void ShowGameOverPanel()
    {
        int remainingEnemies = Mathf.Max(0, currentSpawnedEnemiesCount - currentDefeatedEnemiesCount);

        GOP_LV_txt.text = currentLevel.ToString();
        GOP_DefeatedEnemies_txt.text = currentDefeatedEnemiesCount.ToString();
        GOP_RemeaningEnemies_txt.text = remainingEnemies.ToString();

        gameOverPanel.SetActive(true);
    }

    private void PlayUIButtonSound()
    {
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayButtonSound();
        }
    }
}
