using UnityEngine;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{
    void Start()
    {
       
    }

    public void PlayGame()
    {
        Debug.Log("PLAY CLICKED");
        SceneManager.LoadScene("Gameplay");
    }

    public void ExitGame()
    {
        Debug.Log("Exit");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    public void HomeGame()
    {
        Debug.Log("Home");
        SceneManager.LoadScene("Home");
    }
    public void RestartGame()
    {
        Debug.Log("Restart");
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);

    }
}
