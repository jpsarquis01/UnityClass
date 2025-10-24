using UnityEngine;

public class BallDrop : MonoBehaviour
{
    [Header("Manual Drop Settings")]
    [SerializeField] 
    private float cooldown = 0.75f;
    [SerializeField]
    private Transform spawnPoint;
    [SerializeField]
    private Vector3 spawnOffset = new Vector3(0f, -0.2f, 0f);

    private float timer = 0f;

    void Update()
    {
        timer -= Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Space) && timer <= 0f)
        {
            Debug.Log("Space Enter");
            if (Pachinko_GM.Instance != null)
            {
                Vector3 pos;
                if (spawnPoint != null)
                {
                    pos = spawnPoint.position + spawnOffset;
                }
                else
                {
                    pos = transform.position + spawnOffset;
                }
                pos.z = 0f;
                Pachinko_GM.Instance.SpawnBallAt(pos);
            }

            timer = cooldown;
        }
    }
}
