
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class KingdomLevelTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    [SerializeField] private float startingTime = 200f;

    [Header("UI References")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject gameOverPanel;

    private float remainingTime;
    private bool isGameOver;
    private bool isStopped;
    private bool isRestarting;

    private void Awake()
    {
        remainingTime = Mathf.Max(1f, startingTime);
    }

    private void Start()
    {
        // Start every new scene at normal game speed.
        Time.timeScale = 1f;

        isGameOver = false;
        isStopped = false;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateTimerDisplay();
    }

    private void Update()
    {
        // Allow restarting even while the game is paused.
        if (isGameOver)
        {
            Keyboard keyboard = Keyboard.current;

            if (keyboard != null &&
                keyboard.rKey.wasPressedThisFrame)
            {
                RestartLevel();
            }

            return;
        }

        if (isStopped)
            return;

        // Count down using elapsed time, not frame count.
        remainingTime -= Time.deltaTime;
        remainingTime = Mathf.Max(0f, remainingTime);

        UpdateTimerDisplay();

        if (remainingTime <= 0f)
        {
            TriggerGameOver();
        }
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        int seconds = Mathf.CeilToInt(remainingTime);

        timerText.text = seconds.ToString("000");

        // Make the timer red during the last 20 seconds.
        timerText.color = seconds <= 20
            ? new Color(1f, 0.3f, 0.3f)
            : Color.white;
    }

    private void TriggerGameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;

        remainingTime = 0f;
        UpdateTimerDisplay();

        Debug.Log("GAME OVER: Time has expired!");

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // Pause physics and normal game-time progression.
        Time.timeScale = 0f;
    }

    public void RestartLevel()
    {
        if (isRestarting)
            return;

        isRestarting = true;

        // Restore time before reloading the scene.
        Time.timeScale = 1f;

        Scene currentScene = SceneManager.GetActiveScene();

        SceneManager.LoadScene(currentScene.name);
    }

    // Can be called when the exit transition begins.
    public void StopTimer()
    {
        isStopped = true;
    }

    private void OnDestroy()
    {
        // Avoid leaving the next scene paused.
        if (isGameOver && Time.timeScale == 0f)
        {
            Time.timeScale = 1f;
        }
    }
}
