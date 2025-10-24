using UnityEngine;
using UnityEngine.UIElements;

public class SpinTubes : MonoBehaviour
{
    [SerializeField]
    private bool shoulldRotate = false;
    [SerializeField]
    private bool shouldMoveSideToSide = false;
    [SerializeField]
    private float rotationSpeed = 90.0f;
    [SerializeField]
    private float moveDistance = 2.0f;
    [SerializeField]
    private float moveSpeed = 2.0f;

    private Vector3 initialPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (shoulldRotate)
        {
            RotateObj();
        }
        if (shouldMoveSideToSide)
        {
            MoveObj();
        }
    }

    private void RotateObj()
    {
        transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
    }

    private void MoveObj()
    {
        float xOffset = Mathf.Sin(Time.time * moveSpeed) * moveDistance * 0.5f;
        transform.position = new Vector3(initialPosition.x + xOffset, initialPosition.y, initialPosition.z);
    }
}
