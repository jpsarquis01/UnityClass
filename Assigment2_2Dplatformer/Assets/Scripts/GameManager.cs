using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private GameObject instructionsPanel;
    [SerializeField]
    private PlayerController[] players;

    private bool started = false;

    private void Start()
    {
        if (instructionsPanel != null)
        {
            instructionsPanel.SetActive(true);
        }
        Time.timeScale = 0f;

        if(players != null)
        {
            foreach (var player in players)
            {
                if (player != null)
                {
                    player.SetInputEnable(false);
                }
            }
        }
    }

    private void Update()
    {
        if(started)
        {
            return;
        }

        if(Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            StartGame();
        }
    }

    public void StartGame()
    {
        if (started)
        {
            return;
        }
        
        started = true;

        if (instructionsPanel != null)
        {
            instructionsPanel.SetActive(false);
        }
        Time.timeScale = 1f;

        if(players != null)
        {
            foreach (var player in players)
            {
                if(player != null)
                {
                    player.SetInputEnable(true);
                }
            }
        }
    }
}
