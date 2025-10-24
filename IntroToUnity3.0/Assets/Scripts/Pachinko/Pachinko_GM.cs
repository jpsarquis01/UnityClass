using UnityEngine;
using TMPro;


public class Pachinko_GM : MonoBehaviour
{
    [SerializeField]
    private TMP_Text scoreText = null;
    [SerializeField]
    private GameObject ballsPrefab = null;
    [SerializeField]
    private GameObject badBallsPrefab = null;
    [SerializeField]
    private float badBallsChance = 0.1f;

    private int score = 0;
    private static Pachinko_GM instance = null;
    // Singleton instance
    public static Pachinko_GM Instance { get { return instance; } }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Spawns a ball at the given position
    public void SpawnBallAt(Vector3 spawnPosition)
    {
        GameObject prefab = (Random.value < badBallsChance) ? badBallsPrefab : ballsPrefab;

        // Safety check
        if (prefab == null)
        {
            Debug.LogWarning("Prefab not set");
            return;
        }
        Instantiate(prefab, spawnPosition, Quaternion.identity);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UpdateScoreDisplay();
    }

    public void AddToScore(int amount)
    {
        score += amount;
        UpdateScoreDisplay();
    }
    private void UpdateScoreDisplay()
    {
        scoreText.text = "Score: " + score.ToString();
    }
}
