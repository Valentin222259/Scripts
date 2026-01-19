using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    public void Retry()
    {
        SceneManager.LoadScene("Main Scene"); // Use your gameplay scene name
        Time.timeScale = 1f; // Reset time in case it was paused

        // Optional: restart the game music
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayMusic("Game");
        }
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu"); // Use your main menu scene name
        Time.timeScale = 1f; // Reset time

        // Optional: play menu music
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayMusic("Main Menu");
        }
    }
}