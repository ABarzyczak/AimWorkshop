using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement; // Required for Restarting
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance; // Easy access for other scripts
    public Spawner spawner;

    [Header("UI Panels")]
    public GameObject resultsPanel;
    public GameObject pausePanel;
    public GameObject startPanel;
    public GameObject mainCanvas;

    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI scoreText2;
    public TextMeshProUGUI timerText;
    public Slider sensitivitySlider;

    [Header("Game State")]
    public float timeRemaining = 30f;
    public bool isGameActive = false;
    public bool isPaused = false;
    private int score = 0;

    private cameraLook cameraLookScript;

    void Awake() => Instance = this;

    void Start()
    {
        UnlockCursor();
        cameraLookScript = FindFirstObjectByType<cameraLook>();
        spawner = FindFirstObjectByType<Spawner>();

        // Setup Slider
        if (cameraLookScript != null)
            sensitivitySlider.value = cameraLookScript.mouseSensitivity;

        sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
    }

    void Update()
    {
        // 1. Check for ESC Key
        if (Input.GetKeyDown(KeyCode.Escape) && timeRemaining > 0 && isGameActive)
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }

        // 2. Handle Timer
        if (isGameActive && !isPaused)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                timerText.text = "Time: " + timeRemaining.ToString("F1") + "s";
            }
            else
            {
                TimeUp();
            }
        }
    }

    void TimeUp()
    {
        isGameActive = false;
        scoreText2.text = "Score: " + score.ToString();
        resultsPanel.SetActive(true);
        mainCanvas.SetActive(false);
        UnlockCursor();
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f; // Freezes game logic/physics
        pausePanel.SetActive(true);
        UnlockCursor();
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f; // Resumes game logic
        pausePanel.SetActive(false);
        LockCursor();
    }

    public void StartGame()
    {
        isGameActive = true;
        Time.timeScale = 1f;
        mainCanvas.SetActive(true);
        startPanel.SetActive(false);
        LockCursor();
    }

    // --- SHARED ACTIONS ---
    [System.Obsolete]
    public void RestartGame()
    {
        Time.timeScale = 1f;
        timeRemaining = 30f;
        score = 0;
        isGameActive = false;
        isPaused = false;

        resultsPanel.SetActive(false);
        pausePanel.SetActive(false);
        mainCanvas.SetActive(false);
        startPanel.SetActive(true);

        scoreText.text = "Score: " + score.ToString();

        spawner.ClearExistingTargets();
            
        UnlockCursor();
    }

    public void SetSensitivity(float val)
    {
        if (cameraLookScript != null) cameraLookScript.mouseSensitivity = val;
    }

    void LockCursor() { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
    void UnlockCursor() { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }

    public void AddScore()
    {
        score++;
        scoreText.text = "Score: " + score;
    }
}