using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class AI_Controller : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;   

    private MouseClick inputActions = null;
    private InputAction clickAction = null;

    private void Awake()
    {
        inputActions = new MouseClick();
        clickAction = inputActions.Mouse.Click;
        clickAction.performed += OnMouseClick;

        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
    }

    private void OnEnable()
    {
        inputActions.Enable();
        clickAction.Enable();
    }

    private void OnDisable()
    {
        clickAction.Disable();
        inputActions.Disable();
    }

    void OnMouseClick(InputAction.CallbackContext context)
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray camaraRay = Camera.main.ScreenPointToRay(mousePosition);
        RaycastHit hitInfo;

        if (Physics.Raycast(camaraRay, out hitInfo, 100.0f))
        {
            if (hitInfo.collider != null)
            {
                agent.SetDestination(hitInfo.point);
            }
        }
    }
}
