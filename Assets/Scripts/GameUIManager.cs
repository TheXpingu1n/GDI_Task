using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager instance;
    static bool isRestarting = false;
    [Header("Panels")]
    [SerializeField] GameObject startMenuPanel;
    [SerializeField] GameObject hudPanel;
    [SerializeField] GameObject gameOverPanel;

    [Header("HUD Texts")]
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI detailsText;
   // [SerializeField] TextMeshProUGUI coinsText;

    [Header("Game Over Texts")]
    [SerializeField] TextMeshProUGUI finalScoreText;
    [SerializeField] TextMeshProUGUI highScoreText;

    [Header("Score Settings")]
    [SerializeField] Transform player;
    [SerializeField] float distanceMultiplier = 1f;
    [SerializeField] int enemyKillPoints = 50;
    [SerializeField] int coinPoints = 10;

    float startZ;
    float distanceScore;
    int enemiesKilled;
    int coinsCollected;
    int totalScore;
    bool isGameStarted = false;
    bool isGameOver = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (player != null) startZ = player.position.z;
        UpdateHUD();

        if (isRestarting)
        {
            isRestarting = false;
            StartGame();
        }
        else
        {
            Time.timeScale = 0f;
            if (startMenuPanel != null) startMenuPanel.SetActive(true);
            if (hudPanel != null) hudPanel.SetActive(false);
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
        }
    }

    void Update()
    {
        if (!isGameStarted || isGameOver || player == null) return;

        float distance = Mathf.Max(0f, player.position.z - startZ);
        distanceScore = distance * distanceMultiplier;
        RecalculateScore();
    }

    public void StartGame()
    {
        isGameStarted = true;
        Time.timeScale = 1f;

        if (startMenuPanel != null) startMenuPanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(true);
    }

    public void AddEnemyKill()
    {
        if (!isGameStarted || isGameOver) return;
        enemiesKilled++;
        if (AudioManager.instance != null) AudioManager.instance.PlayEnemyKill();
        RecalculateScore();
    }

    public void AddCoin()
    {
        if (!isGameStarted || isGameOver) return;
        coinsCollected++;
        if (AudioManager.instance != null) AudioManager.instance.PlayCoin();
        RecalculateScore();
    }

    void RecalculateScore()
    {
        totalScore = Mathf.FloorToInt(distanceScore) + (enemiesKilled * enemyKillPoints) + (coinsCollected * coinPoints);
        UpdateHUD();
    }

    void UpdateHUD()
    {
        if (scoreText != null)
            scoreText.text = "SCORE: " + totalScore;

        if (detailsText != null)
            detailsText.text = $"Dist: {Mathf.FloorToInt(distanceScore)}m  |  Coins: {coinsCollected}  |  Kills: {enemiesKilled}";
    }

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        Time.timeScale = 0f;

        if (AudioManager.instance != null) AudioManager.instance.PlayGameOver();

        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (totalScore > highScore)
        {
            highScore = totalScore;
            PlayerPrefs.SetInt("HighScore", highScore);
        }

        if (hudPanel != null) hudPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (finalScoreText != null) finalScoreText.text = "FINAL SCORE: " + totalScore;
        if (highScoreText != null) highScoreText.text = "HIGH SCORE: " + highScore;
    }

    public void RestartGame()
    {
        isRestarting = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
