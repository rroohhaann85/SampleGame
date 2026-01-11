using UnityEngine;

public class Gem : MonoBehaviour
{
    public static int gemCount = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            gemCount++;
            Destroy(gameObject);
        }
    }
}
