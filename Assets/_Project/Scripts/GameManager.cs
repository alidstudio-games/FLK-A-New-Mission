using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI defeatedEnemiesTxt;
    [SerializeField] private TextMeshProUGUI spawnedEnemiesTxt;
    [SerializeField] private TextMeshProUGUI levelTxt;

    public bool isGameOver = false;

    public void ManageDefeatedEnemiesCount(int defeatedEnemiesCount)
    {
        defeatedEnemiesTxt.text = $"{defeatedEnemiesCount}";
    }

    public void ManageSpawnedEnemiesCount(int remeaningEnemiesCount)
    {
        spawnedEnemiesTxt.text = $"{remeaningEnemiesCount}";
    }

    public void ManageLevelCount(int currentLevel)
    {
        levelTxt.text = $"{currentLevel}";
    }
}
