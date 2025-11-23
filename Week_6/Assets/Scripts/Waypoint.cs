using UnityEngine;

public class WayPoint : MonoBehaviour
{
    [SerializeField]
    private float gizmoRadius = 1.0f;
    [SerializeField]
    private Color gizmoColor = Color.yellow;

    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        Gizmos.DrawSphere(transform.position, gizmoRadius);
    }
}
