using UnityEngine;
using UnityEngine.InputSystem;

public class PressEnterToStart : MonoBehaviour
{
    [SerializeField] private GameObject startCanvas; 
    [SerializeField] private GameObject player;      

    private bool gameStarted = false;

    void Start()
    {
        Time.timeScale = 0f;

        if (player != null)
            player.SetActive(false);
    }

    void Update()
    {
        if (gameStarted) return;

        if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
        {
            if (startCanvas != null)
                startCanvas.SetActive(false);

            Time.timeScale = 1f;

            if (player != null)
                player.SetActive(true);

            gameStarted = true;
        }
    }
}