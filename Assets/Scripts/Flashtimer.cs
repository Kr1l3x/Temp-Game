// TimerFlash.cs
// Flashes a TextMeshPro timer label red once the countdown reaches 10 seconds or less.
using UnityEngine;
using TMPro;

public class TimerFlash : MonoBehaviour
{
    [Tooltip("The TextMeshPro timer label to flash red.")]
    [SerializeField] private TMP_Text timerText;

    [Tooltip("Starting countdown duration in seconds (should match your timer).")]
    [SerializeField] private float timeRemaining = 60f;

    [Tooltip("How fast the timer blinks between red and white.")]
    [SerializeField] private float flashSpeed = 4f;

    void Update()
    {
        if (timerText == null) return;

        if (timeRemaining > 0f)
        {
            timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);

            if (timeRemaining <= 10f)
            {
                bool isRed = Mathf.PingPong(Time.time * flashSpeed, 1f) > 0.5f;
                timerText.color = isRed ? Color.red : Color.white;
            }
        }
        else
        {
            timerText.color = Color.red;
        }
    }
}
