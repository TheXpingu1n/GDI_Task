using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
// The GameUIManager class manages the game's user interface (UI) elements,
// including the start menu, HUD, and game over screens.
// It tracks the player's score based on distance traveled, enemies killed, and coins collected.
// The class also handles game state transitions,
// such as starting the game, triggering game over, and restarting the game.
// It uses a singleton pattern to allow easy access from other scripts,
// such as the ItemCollector and PlayerLife scripts.
public class GameUIManager : MonoBehaviour
{
    // Singleton instance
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
    // Score tracking variables
    // These variables are used to track the player's score based on
    // distance traveled, enemies killed, and coins collected.
    // The total score is calculated as the sum of these components.
    // The distance score is calculated by multiplying the distance traveled by a multiplier.
    // The enemies killed and coins collected are multiplied by their respective point values.
    // The total score is updated in real-time and displayed on the HUD.
    // The game state is managed using boolean flags to determine if the game has started or if it is over.
    // The score is recalculated whenever the player kills an enemy or collects a coin.
    // The HUD is updated to reflect the current score and details.
    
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
        // Initialize the starting Z position of the player
        if (player != null) startZ = player.position.z;
        UpdateHUD();
        // If the game is restarting, start the game immediately without showing the start menu
        if (isRestarting)
        {
            isRestarting = false;
            StartGame();
        }
        else
        {
            // If the game is not restarting, show the start menu and pause the game
            Time.timeScale = 0f;
            if (startMenuPanel != null) startMenuPanel.SetActive(true);
            if (hudPanel != null) hudPanel.SetActive(false);
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
        }
    }

    void Update()
    {
        if (!isGameStarted || isGameOver || player == null) return;

        // Calculate the distance traveled by the player and update the distance score
        // The distance score is calculated by subtracting the starting Z position from the player's current Z position.
        // The result is multiplied by the distance multiplier to get the final distance score.
        float distance = Mathf.Max(0f, player.position.z - startZ);
        distanceScore = distance * distanceMultiplier;
        RecalculateScore();
    }

    public void StartGame()
    {
        isGameStarted = true;
        Time.timeScale = 1f;
        // Hide the start menu panel and show the HUD panel when the game starts
        if (startMenuPanel != null) startMenuPanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(true);
    }

    public void AddEnemyKill()
    {
        // Increment the number of enemies killed and update the score
        if (!isGameStarted || isGameOver) return;
        enemiesKilled++;
        if (AudioManager.instance != null) AudioManager.instance.PlayEnemyKill();
        RecalculateScore();
    }

    public void AddCoin()
    {
        // Increment the number of coins collected and update the score
        // Play the coin collection sound effect if the AudioManager instance is available
        // The score is recalculated after collecting a coin to reflect the updated total score.
        if (!isGameStarted || isGameOver) return;
        coinsCollected++;
        if (AudioManager.instance != null) AudioManager.instance.PlayCoin();
        RecalculateScore();
    }

    void RecalculateScore()
    {
        // Recalculate the total score based on distance traveled, enemies killed, and coins collected
        totalScore = Mathf.FloorToInt(distanceScore) + (enemiesKilled * enemyKillPoints) + (coinsCollected * coinPoints);
        UpdateHUD();
    }

    void UpdateHUD()
    {
        // Update the HUD text elements with the current score and details
        // The score text displays the total score,
        // while the details text shows the distance traveled, coins collected, and enemies killed.
        if (scoreText != null)
            scoreText.text = "SCORE: " + totalScore;

        if (detailsText != null)
            detailsText.text = $"Dist: {Mathf.FloorToInt(distanceScore)}m  |  Kills: {enemiesKilled}";
    }

    public void TriggerGameOver()
    {
        // Handle the game over state by stopping the game and displaying the game over panel
        if (isGameOver) return;
        isGameOver = true;
        Time.timeScale = 0f;

        if (AudioManager.instance != null) AudioManager.instance.PlayGameOver();
        
        // Check and update the high score if the current total score is higher
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        // If the current total score exceeds the stored high score, update it
        if (totalScore > highScore)
        {
            highScore = totalScore;
            PlayerPrefs.SetInt("HighScore", highScore);
        }
        
        // Update the HUD and game over panels with the final score and high score
        if (hudPanel != null) hudPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (finalScoreText != null) finalScoreText.text = "FINAL SCORE: " + totalScore;
        if (highScoreText != null) highScoreText.text = "HIGH SCORE: " + highScore;
    }

    public void RestartGame()
    {
        // Restart the game by reloading the current scene
        isRestarting = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
