using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        // Ensure time is running normally when starting a fresh game
        Time.timeScale = 1f;
        SceneManager.LoadScene(1); 
    }

    public void QuitGame()
    {
        // Note: Application.Quit doesn't do anything in the Unity Editor, 
        // so we add a Debug.Log to confirm it works during testing.
        Debug.Log("Game Quit!"); 
        Application.Quit();
    }
}