using UnityEngine;

public class DropItem : MonoBehaviour
{
    [Header("Manual Drop Settings")]
    [SerializeField] private KeyCode dropKey = KeyCode.Space;

    private void Update()
    {
        // Manual trigger — player presses Space
        if (Input.GetKeyDown(dropKey))
        {
            GameManager.Instance?.SendMessage("SpawnItems", SendMessageOptions.DontRequireReceiver);
        }
    }
}
