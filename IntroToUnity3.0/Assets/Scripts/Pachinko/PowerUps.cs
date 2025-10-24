using UnityEngine;
using UnityEngine.Pool;

public class PowerUps : MonoBehaviour
{
    [SerializeField]
    private LayerMask allowLayers;
    [SerializeField]
    private PhysicsMaterial2D bounceMaterial;
    [SerializeField]
    private PhysicsMaterial2D notBouncyMaterial;
    [SerializeField]
    private bool useBouncyMaterial = true;
    [SerializeField]
    private Sprite BouncySprite;
    [SerializeField]
    private Sprite NotBouncySprite;

    private SpriteRenderer spriteRenderer;
    private Collider2D triggerCol;

    //Switching Sprite does not work :(

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        UpdateSpriteVisual();
    }

    private void OnValidate()
    {
        // Ensure spriteRenderer is assigned
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
        UpdateSpriteVisual();
    }

    private void UpdateSpriteVisual()
    {
        if (spriteRenderer != null)
        {
            return;
        }

        // Update the sprite based on the current material setting
        spriteRenderer.sprite = useBouncyMaterial ? BouncySprite : NotBouncySprite;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Only affect objects with a Rigidbody2D
        if (collision == null || collision.attachedRigidbody == null)
        {
            return; 
        }

        if((allowLayers.value & (1 << collision.gameObject.layer)) == 0)
        {
            return; // Layer not allowed
        }

        var col = collision.GetComponent<Collider2D>();
        if (col != null)
        {
            col.sharedMaterial = useBouncyMaterial ? bounceMaterial : notBouncyMaterial;
        }

        // Hides powerUp and respawns it after a delay
        StartCoroutine(RespawnAfterDelay());
    }

    private System.Collections.IEnumerator RespawnAfterDelay()
    {
        var renders = GetComponentsInChildren<Renderer>(true);
        var collider = GetComponentsInChildren<Collider2D>();

        foreach (var r in renders)
        {
            r.enabled = false;
        }
        foreach (var c in collider)
        {
            c.enabled = false;
        }
        yield return new WaitForSeconds(5.0f);
        foreach (var r in renders)
        {
            r.enabled = true;
        }
        foreach (var c in collider)
        {
            c.enabled = true;
        }
    }
}
