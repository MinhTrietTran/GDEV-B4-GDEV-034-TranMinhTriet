using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int RescuedCount { get; private set; }
    public int DeadCount { get; private set; }
    public float RemainingTime { get; private set; } = 60f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        RemainingTime -= Time.deltaTime;
        if (RemainingTime <= 0)
        {
            EndGame();
        }
    }

    public void IncrementRescued()
    {
        RescuedCount++;
    }

    public void IncrementDead()
    {
        DeadCount++;
        if (DeadCount >= 3)
        {
            EndGame();
        }
    }

    private void EndGame()
    {
        // Placeholder for win/lose logic
        Debug.Log(DeadCount >= 3 ? "Game Over: You Lose" : "Game Over: You Win");
    }
}