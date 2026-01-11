using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    // Restart current level
    public void RestartGame()
    {
        Time.timeScale = 1f; // resume time
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Go to Main Menu scene
    public void GoToMenu()
    {
        Time.timeScale = 1f; // resume time
        SceneManager.LoadScene("Home"); // exact menu scene name
    }
}
