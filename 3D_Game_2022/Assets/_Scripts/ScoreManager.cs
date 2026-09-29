using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    private int score = 0;
    private TextMeshProUGUI scoreText;

    public int winScore = 50; // Default for Level 1

    public GameObject winPanel;
    public TextMeshProUGUI finalScoreText;

    void Awake()
    {
        instance = this;
        scoreText = GameObject.Find("ScoreText")?.GetComponent<TextMeshProUGUI>();

        // Set different win scores per level
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "SampleScene 1") // Level 2
            winScore = 80;
        else if (sceneName == "SampleScene 2") // Level 3
            winScore = 50;   // Adjusted for 5 cubes (you can change this)
    }

    public void AddScore(int points)
    {
        score += points;

        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (score >= winScore)
        {
            WinGame();
        }
    }

    private void WinGame()
    {
        Debug.Log("🎉 YOU WIN! Final Score: " + score);

        if (winPanel != null)
        {
            winPanel.SetActive(true);
            if (finalScoreText != null)
                finalScoreText.text = "Final Score: " + score;
        }

        Time.timeScale = 0f;
    }
}