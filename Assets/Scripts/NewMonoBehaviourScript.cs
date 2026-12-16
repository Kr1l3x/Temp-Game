using UnityEngine;
using TMPro;

public class TimerReset : MonoBehaviour
{
    [Header("HUD Text References")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text timerText;

    [Header("Reset Values")]
    [SerializeField] private int defaultLives = 3;
    [SerializeField] private float startingTime = 60f;

    public int score = 0;
    public int lives = 3;
    public float timeRemaining = 60f;

    void Start()
    {
        timeRemaining = startingTime;
        lives = defaultLives;
    }

    void Update()
    {
        if (timeRemaining > 0f)
        {
            timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
        }

        if (timeRemaining <= 0f)
        {
            ResetOnTimeout();
        }
    }

    public void ResetOnTimeout()
    {
        score = 0;
        lives = defaultLives;
        timeRemaining = startingTime;

        if (scoreText != null) scoreText.text = "Score: " + score;
        if (livesText != null) livesText.text = "Lives: " + lives;
        if (timerText != null)
        {
            timerText.color = Color.white;
            timerText.text = "Time: " + timeRemaining.ToString("F1");
        }
    }
}