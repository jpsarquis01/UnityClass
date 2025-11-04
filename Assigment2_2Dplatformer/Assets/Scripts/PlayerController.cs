using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 10.0f;
    [SerializeField]
    private float jumpSpeed = 30.0f;
    [SerializeField]
    private GroundCheck groundCheck = null;
    [SerializeField]
    private Animator animator = null;
    [SerializeField]
    private GameObject levelCompletedPanel;
    [SerializeField] 
    private GameObject noTimeLeftPanel;
    [SerializeField]
    private bool pauseOnLevelComplete = true;
    [SerializeField]
    private float levelTimer;
    [SerializeField]
    private TMP_Text timerText;
    [SerializeField]
    private bool isChaser = false;
    [SerializeField]
    private float stealCoolDown = 1.0f;

    private float stealTimer = -99.0f;
    private float timeRemaining;
    private bool levelEnded = false;
    private Rigidbody2D rigidBody = null;
    private PlayerInput playerInput = null;
    private InputAction moveAction = null;
    private InputAction jumpAction = null;
    private float direction = 1.0f;
    private bool isJumping = false;
    private bool isFalling = false;
    private Vector3 startingPosition = Vector3.zero;
    public bool IsChaser => isChaser;

    private int coinCounter = 0;
    public TMP_Text coinText;
    private void Awake()
    {
        timeRemaining = levelTimer;

        rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playerInput = new PlayerInput();
        if (gameObject.name.Contains ("Player1"))
        {
            moveAction = playerInput.Player.Move;
            jumpAction = playerInput.Player.Jump;
        }
        else if (gameObject.name.Contains ("Player2"))
        {
            moveAction = playerInput.Player2.Move;
            jumpAction = playerInput.Player2.Jump;
        }

        jumpAction.performed += OnJump;

        startingPosition = transform.position;
    }

    private void OnEnable()
    {
        playerInput.Enable();
        moveAction.Enable();
        jumpAction.Enable();
    }

    private void OnDisable()
    {
        playerInput.Disable();
        moveAction.Disable();
        jumpAction.Disable();
    }

    private void Start()
    {
        if (levelCompletedPanel != null)
        {
            levelCompletedPanel.SetActive(false);
        }
    }

    void Update()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        rigidBody.linearVelocityX = moveInput.x * moveSpeed;

        if (Mathf.Abs(moveInput.x) > 0.1f)
        {
            direction = (moveInput.x > 0) ? 1.0f : -1.0f;
        }

        float speed = Mathf.Abs(rigidBody.linearVelocityX);
        if (!groundCheck.isGrounded && rigidBody.linearVelocityY <= 1.0f)
        {
            isFalling = true;
            isJumping = false;
        }
        else if (groundCheck.isGrounded)
        {
            isFalling = false;
        }

        animator.SetFloat("Direction", direction);
        animator.SetFloat("Speed", speed);
        animator.SetBool("IsJumping", isJumping);
        animator.SetBool("IsFalling", isFalling);

        if (isFalling && transform.position.y < -20.0f)
        {
            transform.position = startingPosition;
        }

        if (!levelEnded)
        {
            timeRemaining -= Time.deltaTime;
            if (timeRemaining <= 0.0f)
            {
                timeRemaining = 0.0f;
            }
            if (timerText != null)
            {
                int secs = Mathf.CeilToInt(timeRemaining);
                int m = secs / 60;
                int s = secs % 60;
                timerText.text = $"Time: {m:00}:{s:00}";
            }

            if (timeRemaining <= 0.0f)
            {
                EndLevelToTime();
            }
        }

    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (groundCheck.isGrounded && rigidBody.linearVelocityY <= 0.1f)
        {
            rigidBody.linearVelocityY = jumpSpeed;
            isJumping = true;
            isFalling = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("coin") && !isChaser)
        {
            coinCounter++;
            coinText.text = "Coins: " + coinCounter.ToString();
            if (coinCounter >= 10)
            {
                EndLevel1();
            }
        }

        if (!isChaser) return;

        // Touching a player
        if (collision.gameObject.TryGetComponent<PlayerController>(out var otherPlayer))
        {
            // Only steal from non-chasers 
            if (otherPlayer != null && !otherPlayer.isChaser)
            {
                if (Time.time - stealTimer >= stealCoolDown)
                {
                    stealTimer = Time.time;

                    // take 1 coin from collector
                    otherPlayer.AddCoins(-1);
                }
            }
        }

    }

    public void AddCoins(int delta)
    {
        coinCounter = Mathf.Max(0, coinCounter + delta);
        if (coinText != null)
        {
            coinText.text = "Coins: " + coinCounter.ToString();
        }

        if(coinCounter >= 10 && !levelEnded)
        {
            EndLevel1();
        }
    }

    private void EndLevel1()
    {
        if (levelEnded)
        {
            return;
        }
        levelEnded = true;

        Debug.Log("Level 1 Complete! All coins collected.");
        moveAction.Disable();
        jumpAction.Disable();
        animator.SetFloat("Speed", 0);

        if(levelCompletedPanel != null)
        {
            levelCompletedPanel.SetActive(true);
        }
        if (pauseOnLevelComplete)
        {
            Time.timeScale = 0.0f;
        }
    }

    private void EndLevelToTime()
    {
        if (levelEnded)
        {
            return;
        }
        levelEnded = true;
        Debug.Log("Level Complete! Time's up.");
        moveAction.Disable();
        jumpAction.Disable();
        animator.SetFloat("Speed", 0);
        if (noTimeLeftPanel != null)
        {
            noTimeLeftPanel.SetActive(true);
        }
        if (pauseOnLevelComplete)
        {
            Time.timeScale = 0.0f;
        }
    }

    public void SetInputEnable(bool enable)
    {
        if (enable)
        {
            moveAction.Enable();
            jumpAction.Enable();
        }
        else
        {
            moveAction.Disable();
            jumpAction.Disable();
        }
    }
}