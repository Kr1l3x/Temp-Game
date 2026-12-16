using UnityEngine;
using TMPro;

public class EndGameScoreTracker : MonoBehaviour
{
    [Header("Win Panel Score Texts")]
    [SerializeField] private TMP_Text winFinalScoreText;
    [SerializeField] private TMP_Text winBestScoreText;

    [Header("Lose Panel Score Texts")]
    [SerializeField] private TMP_Text loseFinalScoreText;
    [SerializeField] private TMP_Text loseBestScoreText;

    private const string BestScoreKey = "ScoreAttack_BestScore";

    public void ShowEndScores(int finalCoins, bool didWin)
    {
        CountdownTimer timer = FindFirstObjectByType<CountdownTimer>();
        int timeBonus = (didWin && timer != null) ? Mathf.RoundToInt(timer.GetTimeRemaining() * 10f) : 0;
        int finalScore = (finalCoins * 100) + timeBonus;

        int bestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
        if (finalScore > bestScore)
        {
            bestScore = finalScore;
            PlayerPrefs.SetInt(BestScoreKey, bestScore);
            PlayerPrefs.Save();
        }

        if (winFinalScoreText != null) winFinalScoreText.text = "Final Score: " + finalScore;
        if (loseFinalScoreText != null) loseFinalScoreText.text = "Final Score: " + finalScore;
        if (winBestScoreText != null) winBestScoreText.text = "Best Score: " + bestScore;
        if (loseBestScoreText != null) loseBestScoreText.text = "Best Score: " + bestScore;
    }
}
