using UnityEngine;

public class KillZone : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (respawnPoint != null)
            {

                collision.transform.position = respawnPoint.position;
            }
            else
            {

                collision.gameObject.SetActive(false);
            }
        }

        if (collision.CompareTag("Chaser"))
        {
            if (respawnPoint != null)
            {

                collision.transform.position = respawnPoint.position;
            }
            else
            {

                collision.gameObject.SetActive(false);
            }
        }
    }
}
