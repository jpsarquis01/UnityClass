using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    private int groundContact = 0;
    public bool IsGrounded { get { return groundContact > 0; } }

    private void OnTriggerEnter(Collider collition)
    {
        ++groundContact;
    }

    private void OnTriggerExit(Collider collition)
    {
        --groundContact;
    }
}
