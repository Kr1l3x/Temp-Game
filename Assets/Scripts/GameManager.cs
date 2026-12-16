using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Gameplay References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private BouncingSaw saw;
    [SerializeField] private CountdownTimer timer;
    [SerializeField] private EndGameScoreTracker scoreTracker;

    [Header("UI & Audio")]
    [SerializeField] private GameObject gameplayUI;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private AudioSource bgMusic;

    [Header("Rules & Stretch Level 2")]
    [SerializeField] private int startingLives = 3;
    [SerializeField] private int requiredCoins = 10;
    [SerializeField] private string nextLevelName = "Level2"; 
    [SerializeField] private bool autoLoadNextLevelOnWin = false;
    [SerializeField] private float nextLevelDelay = 2.5f;

    public int Coins { get; private set; }
    public int Lives { get; private set; }
    public bool IsGameOver { get; private set; }
    public bool IsPaused { get; private set; }
    public Vector3 RespawnPosition { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        Coins = 0;
        Lives = startingLives;
        IsGameOver = false;
        IsPaused = false;

        if (gameplayUI != null) gameplayUI.SetActive(true);
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartLevel();
        }

        if (!IsGameOver && Keyboard.current.pKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (IsGameOver) return;

        IsPaused = !IsPaused;
        Time.timeScale = IsPaused ? 0f : 1f;

        if (pausePanel != null) pausePanel.SetActive(IsPaused);
        if (bgMusic != null)
        {
            if (IsPaused) bgMusic.Pause();
            else bgMusic.UnPause();
        }
    }

    public void SetRespawnPoint(Vector3 pos)
    {
        RespawnPosition = pos;
    }

    public void AddCoin(int amount = 1)
    {
        if (IsGameOver || IsPaused) return;
        Coins += amount;
    }

    public void DamagePlayer(int amount = 1)
    {
        if (IsGameOver) return;
        Lives = Mathf.Max(0, Lives - amount);
        if (Lives <= 0)
        {
            EndGame(false);
        }
    }

    public void HealPlayer(int amount = 1)
    {
        if (IsGameOver) return;
        Lives = Mathf.Min(startingLives, Lives + amount);
    }

    public void TryWin()
    {
        if (IsGameOver) return;
        if (Coins >= requiredCoins)
        {
            EndGame(true);
        }
    }

    public void EndGame(bool didWin)
    {
        if (IsGameOver) return;
        IsGameOver = true;
        IsPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (playerMovement != null) playerMovement.Freeze();
        if (saw != null) saw.StopSaw();
        if (timer != null) timer.StopTimer();
        if (bgMusic != null) bgMusic.Stop();
        if (gameplayUI != null) gameplayUI.SetActive(false);

        if (didWin)
        {
            if (winPanel != null) winPanel.SetActive(true);
            if (autoLoadNextLevelOnWin && !string.IsNullOrEmpty(nextLevelName))
            {
                Invoke(nameof(LoadNextLevel), nextLevelDelay);
            }
        }
        else
        {
            if (losePanel != null) losePanel.SetActive(true);
        }

        if (scoreTracker != null)
        {
            scoreTracker.ShowEndScores(Coins, didWin);
        }
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        if (Application.CanStreamedLevelBeLoaded(nextLevelName))
        {
            SceneManager.LoadScene(nextLevelName);
        }
        else
        {
            Debug.LogWarning("Scene '" + nextLevelName + "' not found in Build Settings!");
        }
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
