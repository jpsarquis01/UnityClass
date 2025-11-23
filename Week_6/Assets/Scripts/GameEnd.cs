using UnityEngine;

public class GameEndUI : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private GameObject gameOverCanvas;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            Time.timeScale = 0f;

            if (gameOverCanvas != null)
                gameOverCanvas.SetActive(true);
        }
    }
}
