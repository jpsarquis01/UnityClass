using UnityEngine;

public class DebugPrint : MonoBehaviour
{
    [SerializeField] //  makes accesible to the editor but not on code outside this class
    private int count = 0;
    [SerializeField]
    private float lifetime = 0f;
    private bool firstUpdate = false;
    private bool firstFixedUpdate = false;

    private void Awake()
    {
        Debug.Log("Awake Called");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Awake Called");
    }

    // Update is called once per frame
    void Update()
    {
        if(!firstUpdate)
        {
            Debug.Log("First Update Called");
            firstUpdate = true;
        }

        lifetime -= Time.deltaTime;
        if(lifetime <= 0.0f)
        {
            Destroy(this.gameObject);
        }
    }

    private void FixedUpdate()
    {
        if (!firstFixedUpdate)
        {
            Debug.Log("First Fixed Update Called");
            firstFixedUpdate = true;
        }
    }

    private void OnCollitionEnter2D(Collider2D collision)
    {
        count++;
        Debug.Log("Collision Detected: " + count);
    }

    private void OnDestroy()
    {
        
    }
}
