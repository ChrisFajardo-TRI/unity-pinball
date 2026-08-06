using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [SerializeField] Text scoreText;

    public int Score { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    public void AddScore(int amount)
    {
        Score += amount;
        if (scoreText != null) scoreText.text = $"Score: {Score}";
    }

    public void ResetScore()
    {
        Score = 0;
        if (scoreText != null) scoreText.text = "Score: 0";
    }
}
