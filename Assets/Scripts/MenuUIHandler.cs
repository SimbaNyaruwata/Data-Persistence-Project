using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuUIHandler : MonoBehaviour
{
    public TMP_InputField nameInput;

    public void StartGame()
    {
        // Save the player name to the GameManager
        GameManager.Instance.playerName = nameInput.text;
        // Load the main game scene
        SceneManager.LoadScene("main");
    }

    public void QuitGame()
    {
        // Quit the application
        Application.Quit();

        // This line is only for testing in the Unity Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}