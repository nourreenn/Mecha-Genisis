using UnityEngine;
using UnityEngine.UI;  // For showing timer on UI
using UnityEngine.SceneManagement; // If you want to reload/quit game

public class World : MonoBehaviour
{
    public PlayerHealthBar playerHealth;   // assign your PlayerHealthBar in inspector
    public Text timerText;                 // optional UI text to display countdown

    private float gameDuration = 15f * 60f; // 15 minutes in seconds
    private float timeRemaining;

    void Start()
    {
        timeRemaining = gameDuration;
    }

    void Update()
    {
        if (!Menu.GameStarted) return;
        // Countdown
        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            UpdateTimerUI();
        }
        else
        {
            EndGame("Time is up!");
        }

        // Check if player is dead
        if (playerHealth != null && playerHealth.health <= 0)
        {
            EndGame("Player died!");
        }
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60);
            int seconds = Mathf.FloorToInt(timeRemaining % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    void EndGame(string reason)
    {
        //Debug.Log("Game Over: " + reason);
        // Example actions:
        // SceneManager.LoadScene("GameOverScene");
         //or Application.Quit();

        //enabled = false; // stop updating this script
    }
}
