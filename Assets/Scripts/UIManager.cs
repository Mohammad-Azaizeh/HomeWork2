using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;
    
    public TextMeshProUGUI livesText; 

    private void OnEnable()
    {
        GameEvents.OnScoreChanged += UpdateScore;
        GameEvents.OnLivesChanged += UpdateHealth;
        GameEvents.OnGameOver += ShowGameOver;
    }

    private void OnDisable()
    {
        GameEvents.OnScoreChanged -= UpdateScore;
        GameEvents.OnLivesChanged -= UpdateHealth;
        GameEvents.OnGameOver -= ShowGameOver;
    }

    void Start()
    {
        if (GameManager.Instance != null)
        {
            UpdateScore(GameManager.Instance.Score);
            if (livesText != null)
            {
                UpdateHealth(GameManager.Instance.Lives);
            }
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    void UpdateScore(int newScore)
    {
        if (scoreText != null)
        {
            scoreText.text =  newScore.ToString();
        }
    }
    void UpdateHealth(int currentLives)
    {
        
        if (livesText != null)
        {
            livesText.text =  currentLives.ToString();
        }
    }

    void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }
}
