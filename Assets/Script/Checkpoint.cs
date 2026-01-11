using UnityEngine;
using UnityEngine.SceneManagement;

public class Checkpoint : MonoBehaviour
{
    public GameObject checkpoint;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag ("Checkpoint")){
            Time.timeScale = 1.0f;
            SceneManager.LoadScene("Home");
        
        }
    }
}
