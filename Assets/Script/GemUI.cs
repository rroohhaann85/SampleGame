using UnityEngine;
using TMPro;

public class GemUI : MonoBehaviour
{
    public TextMeshProUGUI gemCountText;

    void Update()
    {
        gemCountText.text = Gem.gemCount.ToString();
    }
}
