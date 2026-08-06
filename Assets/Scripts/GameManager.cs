using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] int startingLives = 3;
    [SerializeField] BallLauncher launcher;
    [SerializeField] Text livesText;
    [SerializeField] Text gameOverText;

    public bool IsPlaying { get; private set; } = true;

    const string HighScoreKey = "HighScore";
    int lives;
    int highScore;

    void Awake()
    {
        Instance = this;
        lives = startingLives;
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
    }

    void Start()
    {
        UpdateLivesText();
        if (gameOverText != null) gameOverText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!IsPlaying &&
            ((Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) || TouchInput.AnyTouchBegan()))
            Restart();
    }

    public void BallDrained()
    {
        if (!IsPlaying) return;
        lives--;
        UpdateLivesText();
        launcher.ResetBall();
        if (AudioManager.Instance != null) AudioManager.Instance.PlayDrain();
        if (lives <= 0) GameOver();
    }

    void GameOver()
    {
        IsPlaying = false;
        int score = ScoreManager.Instance.Score;
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }
        if (AudioManager.Instance != null) AudioManager.Instance.PlayGameOver();
        if (gameOverText != null)
        {
            gameOverText.text = $"GAME OVER\nScore: {score}\nHigh Score: {highScore}\nSpace — restart";
            gameOverText.gameObject.SetActive(true);
        }
    }

    void Restart()
    {
        lives = startingLives;
        IsPlaying = true;
        UpdateLivesText();
        ScoreManager.Instance.ResetScore();
        launcher.ResetBall();
        if (gameOverText != null) gameOverText.gameObject.SetActive(false);
    }

    void UpdateLivesText()
    {
        if (livesText != null) livesText.text = $"Balls: {lives}";
    }
}
