using UnityEngine;
using UnityEngine.UIElements;

public class PachinkiController : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 7.0f;
    
    private Vector3 startPosition = Vector3.zero;

    private void Awake()
    {
        startPosition = transform.position;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Update()
    {
        Vector3 position = transform.position;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            position.x -= moveSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            position.x += moveSpeed * Time.deltaTime;
        }

        // Clamp to Camara Viewport
        var cam = Camera.main;
        if (cam != null)
        {
            Vector3 vp = cam.WorldToViewportPoint(position);
            vp.x = Mathf.Clamp01(vp.x); // Clamp x axis
            position = cam.ViewportToWorldPoint(vp);
        }

        position.z = 0f; // Keep z at 0
        transform.position = position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null && collision.gameObject != null)
        {
            if (collision.gameObject.tag == "GoodBall")
            {
                Debug.Log("Point!");
                Pachinko_GM.Instance.AddToScore(10);
            }
            else if (collision.gameObject.tag == "BadBall")
            {
                Debug.Log("Lose Point!");
                Pachinko_GM.Instance.AddToScore(-10);
            }
            Destroy(collision.gameObject);
        }
    }
}
