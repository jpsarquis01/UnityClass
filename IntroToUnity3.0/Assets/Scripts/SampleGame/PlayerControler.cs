using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    //Move obj to move left to write
    // - Input system
    // - Speed variable
    // - Update in update loop
    //Prevent moving to far left or right
    //Catch falling obj
    //Get points if obj is good and lose points if obj is bad

    [SerializeField]
    private float moveSpeed = 10.0f;
    [SerializeField]
    private float maxDistanceFromStart = 8.0f;
    private Vector3 startPosition = Vector3.zero;

    private void Awake()
    {
        startPosition = transform.position;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 position = transform.position;

        if (Input.GetKey(KeyCode.A)|| Input.GetKey(KeyCode.LeftArrow))
        {
            position.x -= moveSpeed *Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            position.x += moveSpeed * Time.deltaTime;
        }

        float distanceFromStart = position.x - startPosition.x;
        if(Mathf.Abs(distanceFromStart) > maxDistanceFromStart)
        {
            if(distanceFromStart > 0)
            {
                position.x = startPosition.x - maxDistanceFromStart;
            }
            else
            {
                position.x = startPosition.x + maxDistanceFromStart;
            }
        }
        transform.position = position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
       if(collision != null && collision.gameObject != null)
       {
           if(collision.gameObject.tag == "Mushroom")
           {
                Debug.Log("Point!");
                GameManager.Instance.AddToScore(10);
            }
           else if (collision.gameObject.tag == "Bomb")
            {
                Debug.Log("Lose Point!");
                GameManager.Instance.AddToScore(-10);
            }
            Destroy(collision.gameObject);
       }
    }
}
