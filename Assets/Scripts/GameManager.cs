using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public string playerName;
    public int highScore;
    public string highScoreName;

    void Awake()
    {
        // Singleton pattern - keeps this object alive between scenes
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Load the high score when the game starts
        LoadHighScore();
    }

    public void SaveHighScore(int score, string name)
    {
        highScore = score;
        highScoreName = name;

        // Save to PlayerPrefs (persists between sessions)
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.SetString("HighScoreName", highScoreName);
        PlayerPrefs.Save(); // Force save to disk
    }

    void LoadHighScore()
    {
        // Load from PlayerPrefs (0 and empty string are defaults if not found)
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreName = PlayerPrefs.GetString("HighScoreName", "");
    }
}