using UnityEngine;
using TMPro;

public class CountdownTimer : MonoBehaviour
{
    [SerializeField] private float timeRemaining = 60f;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private bool resetLevelAtZero = true; // Resets coins to 0 and lives to 3 at 00:00
    private bool isStopped = false;

    public float GetTimeRemaining() { return timeRemaining; }

    public void StopTimer()
    {
        isStopped = true;
    }

    void Update()
    {
        if (isStopped) return;

        if (timeRemaining > 0f)
        {
            timeRemaining -= Time.deltaTime;
            if (timeRemaining < 0f) timeRemaining = 0f;

            // Flash the timer red in the last 10 seconds
            if (timeRemaining <= 10f && timerText != null)
            {
                bool isRed = Mathf.PingPong(Time.time * 4f, 1f) > 0.5f;
                timerText.color = isRed ? Color.red : Color.white;
            }

            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            if (timerText != null)
            {
                timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
            }
        }
        else
        {
            isStopped = true;
            if (timerText != null) timerText.color = Color.red;

            if (GameManager.Instance != null)
            {
                if (resetLevelAtZero)
                {
                    GameManager.Instance.RestartLevel();
                }
                else
                {
                    GameManager.Instance.EndGame(false); // Triggers Lose panel via GameManager!
                }
            }
        }
    }
}
