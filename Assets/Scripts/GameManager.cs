using UnityEngine;

public class GameManager : MonoBehaviour
{
    
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    [SerializeField] private int startingLives = 3;
    public int Score { get; private set; }
    public int Lives { get; private set; }

    public int StartingLives => startingLives;

    private void Awake()
    {
        
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;  
        }
        Score = 0;
        Lives = startingLives;
    }

    private void Start()
    { 
        Time.timeScale = 1f;
        GameEvents.OnScoreChanged?.Invoke(Score);
        GameEvents.OnLivesChanged?.Invoke(Lives);
    }

    public void AddScore(int scoreValue)
    {
        Score += scoreValue;  
        GameEvents.OnScoreChanged?.Invoke(Score);
    }

   
    public void LoseLife()
    {
        if (Lives <= 0) return; 
        Lives--;
        GameEvents.OnLivesChanged?.Invoke(Lives);

        if (Lives <= 0)
        {
            GameEvents.OnGameOver?.Invoke();
            Time.timeScale = 0f;
        }
    }
}
