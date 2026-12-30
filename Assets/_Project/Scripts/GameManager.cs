using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject commandsPanel;
    [SerializeField] private GameObject gameOverPanel;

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
        isPaused = true;
        Time.timeScale = 0;

        commandsPanel.SetActive(true);
    }

    public void ContinueButton()
    {
        isPaused = false;
        Time.timeScale = 1;

        commandsPanel.SetActive(false);
    }

    public void PassToMainMenu()
    {
        Time.timeScale = 1;

        SceneManager.LoadScene("MainMenuScene");
    }

    public void TryAgain()
    {
        EnemySpawner.PrepareRetry(currentLevel);

        isPaused = false;
        isGameOver = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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
}
