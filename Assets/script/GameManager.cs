using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public enum PanelMode { Hidden, Pause, GameOver }

public class GameManager : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] TextMeshProUGUI scoreText;       // HUD Score
    [SerializeField] Image hpFill;                    // HP bar (Filled → Horizontal)
    [SerializeField] TextMeshProUGUI timerText;       // NEW: countdown mm:ss

    [Header("Unified Panel (Pause + Game Over)")]
    [SerializeField] GameObject panelRoot;            // panel container
    [SerializeField] TextMeshProUGUI titleText;       // "Paused" / "Game Over"
    [SerializeField] TextMeshProUGUI finalScore;      // "Score: X" / "Final Score: X"
    [SerializeField] TextMeshProUGUI highScoreText;   // "High Score: Y"
    [SerializeField] Button resumeButton;             // only in Pause
    [SerializeField] Button restartButton;            // both modes
    [SerializeField] Button mainMenuButton;           // both modes

    [Header("Rules")]
    [SerializeField] int startLives = 3;

    [Header("Scenes")]
    [SerializeField] string mainMenuSceneName = "MainMenu"; // optional

    [Header("Timer")]
    [SerializeField] int timerDurationSeconds = 120;  // 2 minutes
    float timeRemaining;
    bool timerActive;

    public bool IsGameOver { get; private set; }
    public bool IsPaused  { get; private set; }

    int score;
    int lives;

    const string HighScoreKey = "HighScore";
    PanelMode mode = PanelMode.Hidden;

    void Start()
    {
        Time.timeScale = 1f;
        IsGameOver = false;
        IsPaused = false;
        lives = startLives;

        // Timer init
        timeRemaining = Mathf.Max(1, timerDurationSeconds);
        timerActive = true;
        UpdateTimerUI();

        if (panelRoot) panelRoot.SetActive(false);
        UpdateUI();

        if (highScoreText)
            highScoreText.text = $"High Score: {PlayerPrefs.GetInt(HighScoreKey, 0)}";
    }

    void Update()
    {
        // Countdown only during active gameplay (not paused, not over)
        if (timerActive && !IsPaused && !IsGameOver)
        {
            timeRemaining -= Time.deltaTime;  // pauses automatically when Time.timeScale=0
            if (timeRemaining <= 0f)
            {
                timeRemaining = 0f;
                UpdateTimerUI();
                EndGame();        // auto game over at 0
                return;
            }
            UpdateTimerUI();
        }
    }

    // ---------- Gameplay API (called by Balloon) ----------
    public void AddScore(int amount)
    {
        if (IsGameOver || IsPaused) return;
        score += amount;
        UpdateUI();
    }

    public void LoseLife(int amount)
    {
        if (IsGameOver || IsPaused) return;
        lives = Mathf.Max(0, lives - amount);
        UpdateUI();
        if (lives <= 0) EndGame();
    }

    public void OnBalloonMissed(BalloonType type)
    {
        if (IsGameOver || IsPaused) return;
        if (type == BalloonType.Good) LoseLife(1);
    }

    // ---------- Panel control ----------
    void SetPanelMode(PanelMode newMode)
    {
        mode = newMode;

        switch (mode)
        {
            case PanelMode.Hidden:
                IsPaused = false;
                if (!IsGameOver) Time.timeScale = 1f;
                if (panelRoot) panelRoot.SetActive(false);
                break;

            case PanelMode.Pause:
                IsPaused = true;
                IsGameOver = false;
                Time.timeScale = 0f;
                if (panelRoot) panelRoot.SetActive(true);
                if (titleText) titleText.text = "Paused";
                if (finalScore) finalScore.text = $"Score: {score}";
                if (highScoreText) highScoreText.text = $"High Score: {PlayerPrefs.GetInt(HighScoreKey, 0)}";
                if (resumeButton)   resumeButton.gameObject.SetActive(true);
                if (restartButton)  restartButton.gameObject.SetActive(true);
                if (mainMenuButton) mainMenuButton.gameObject.SetActive(true);
                break;

            case PanelMode.GameOver:
                IsPaused = false;
                IsGameOver = true;
                Time.timeScale = 0f;

                // Stop timer
                timerActive = false;

                // High score update
                int best = PlayerPrefs.GetInt(HighScoreKey, 0);
                if (score > best)
                {
                    best = score;
                    PlayerPrefs.SetInt(HighScoreKey, best);
                    PlayerPrefs.Save();
                }

                if (panelRoot) panelRoot.SetActive(true);
                if (titleText) titleText.text = "Game Over";
                if (finalScore) finalScore.text = $"Final Score: {score}";
                if (highScoreText) highScoreText.text = $"High Score: {best}";
                if (resumeButton)   resumeButton.gameObject.SetActive(false);
                if (restartButton)  restartButton.gameObject.SetActive(true);
                if (mainMenuButton) mainMenuButton.gameObject.SetActive(true);
                break;
        }
    }

    void EndGame()
    {
        if (IsGameOver) return;   // guard against double calls
        SetPanelMode(PanelMode.GameOver);
    }

    // ---------- Buttons (hook from UI) ----------
    public void OpenPauseMenu()  { if (!IsGameOver) SetPanelMode(PanelMode.Pause); }
    public void ClosePauseMenu() { if (!IsGameOver) SetPanelMode(PanelMode.Hidden); }

    // Soft restart (no scene reload)
    public void ResetGame()
    {
        Time.timeScale = 1f;
        IsGameOver = false;
        IsPaused = false;

        score = 0;
        lives = startLives;

        // Reset timer
        timeRemaining = Mathf.Max(1, timerDurationSeconds);
        timerActive = true;
        UpdateTimerUI();

        UpdateUI();

        if (panelRoot) panelRoot.SetActive(false);
        mode = PanelMode.Hidden;

        foreach (var b in FindObjectsOfType<Balloon>())
            b.ForceRespawn();
    }

    public void GoToMainMenu()
    {
        if (string.IsNullOrEmpty(mainMenuSceneName))
        {
            Debug.LogWarning("MainMenu scene name not set in GameManager.");
            return;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // ---------- UI ----------
    void UpdateUI()
    {
        if (scoreText) scoreText.text = $"Score: {score}";
        if (hpFill)    hpFill.fillAmount = (startLives > 0) ? (float)lives / startLives : 0f;
    }

    void UpdateTimerUI()
    {
        if (!timerText) return;
        int t = Mathf.CeilToInt(timeRemaining);      // show whole seconds
        int m = t / 60;
        int s = t % 60;
        timerText.text = $"{m:00}:{s:00}";
    }
}
