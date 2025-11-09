using UnityEngine;

public class HurtObj : MonoBehaviour
{
    [SerializeField]
    private Rigidbody rb = null;
    [SerializeField]
    private float spinSpeed = 100.0f;
    [SerializeField]
    private Vector3 spinAxis = Vector3.right;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        transform.Rotate(spinAxis * spinSpeed * Time.deltaTime);
    }
}
