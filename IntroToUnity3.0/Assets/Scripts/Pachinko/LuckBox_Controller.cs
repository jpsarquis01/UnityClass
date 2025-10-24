using UnityEngine;

public class LuckBox_Controller : MonoBehaviour
{
    [SerializeField]
    private float scoreMultiplier = 1.0f;

    public void SetMultiplier(float newMultiplier)
    {
        scoreMultiplier = Mathf.Max(0.0f, newMultiplier);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.name.Contains("GoodBall"))
        {
            Award(10, collision);
        }
        else if(collision.name.Contains("BadBall"))
        {
            Award(-5, collision);
        }
    }

    private void Award(int basePoints, Collider2D collision)
    {
        int finalPoints = Mathf.RoundToInt(basePoints * scoreMultiplier);
        Pachinko_GM.Instance.AddToScore(finalPoints);
        Destroy(collision.gameObject);
    }

}
