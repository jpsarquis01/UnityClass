using UnityEngine;
using Unity.Cinemachine;

public class CameraView : MonoBehaviour
{
    [Header("Edge Pan Settings")]
    public float edgeSize = 40f;          
    public float extraLookDistance = 3f;  
    public float panLerpSpeed = 5f;       

    private CinemachineCamera cmCamera;
    private CinemachinePositionComposer positionComposer;
    private Vector3 baseOffset;

    private void Awake()
    {
        cmCamera = GetComponent<CinemachineCamera>();
        positionComposer = GetComponent<CinemachinePositionComposer>();

        if (positionComposer != null)
        {
            baseOffset = positionComposer.TargetOffset;
        }
    }

    private void Update()
    {
        if (positionComposer == null) return;

        Vector2 mouse = Input.mousePosition;

        float dirX = 0f;
        float dirY = 0f;

        // left / right edges
        if (mouse.x <= edgeSize) dirX = -1f;
        else if (mouse.x >= Screen.width - edgeSize) dirX = 1f;

        // bottom / top edges
        if (mouse.y <= edgeSize) dirY = -1f;
        else if (mouse.y >= Screen.height - edgeSize) dirY = 1f;

        Vector2 panDir = new Vector2(dirX, dirY).normalized;

        // move the screen-space offset of the camera
        Vector3 targetOffset = baseOffset + new Vector3(
            panDir.x * extraLookDistance,
            panDir.y * extraLookDistance,
            0f
        );

        positionComposer.TargetOffset = Vector3.Lerp(
            positionComposer.TargetOffset,
            targetOffset,
            Time.deltaTime * panLerpSpeed
        );
    }
}
