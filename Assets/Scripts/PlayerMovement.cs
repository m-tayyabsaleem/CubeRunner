using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;     // Forward speed
    public float turnSpeed = 3f;     // Left/Right speed
    public float minX = -3f;         // Left boundary
    public float maxX = 3f;          // Right boundary

    [Header("References")]
    public Rigidbody playerRb;       // Rigidbody for movement
    public UIManager uiManager;      // UI manager reference
    public ScoreManager scoreManager;// Score manager reference

    [Header("Input States")]
    public bool isTurnLeft = false;  // Left movement flag
    public bool isTurnRight = false; // Right movement flag

    [Header("Audio References")]
    public AudioSource audioSource;  // Audio source for sounds
    public AudioClip runningClip;    // Loop sound while running
    public AudioClip coinClip;       // Coin pickup sound
    public AudioClip gameOverClip;   // Game over sound

    private Vector3 startPos;        // Player start position
    private float distanceCovered = 0f; // Distance traveled
    private float currentX = 0f;     // Smooth sideways movement
    private float currentZ = 0f;     // Smooth forward movement

    // Called when the game starts
    void Start()
    {
        // Save start position
        startPos = transform.position;

        // Get Rigidbody if not assigned
        if (playerRb == null)
        {
            playerRb = GetComponent<Rigidbody>();
        }

        // Play running loop sound
        audioSource.clip = runningClip;
        audioSource.loop = true;
        audioSource.Play();

        // Reset input flags
        isTurnLeft = false;
        isTurnRight = false;
    }

    // Updates distance every frame
    void Update()
    {
        // Calculate and show distance traveled
        distanceCovered = Vector3.Distance(startPos, transform.position);
        uiManager.showDistance((int)distanceCovered);
    }

    // Handles movement in physics updates
    void FixedUpdate()
    {
        // Move only when game is playing
        if (uiManager.currentState == GameStates.Playing)
        {
            MovePlayer();
        }
    }

    // Moves the player forward and sideways
    void MovePlayer()
    {
        // Smooth forward movement
        float targetZ = moveSpeed;
        currentZ = Mathf.Lerp(currentZ, targetZ, 10f * Time.fixedDeltaTime);
        Vector3 forwardMove = new Vector3(0f, 0f, currentZ * Time.fixedDeltaTime);

        // Smooth sideways movement
        float targetX = 0f;
        if (isTurnLeft) targetX = -turnSpeed;
        if (isTurnRight) targetX = turnSpeed;

        currentX = Mathf.Lerp(currentX, targetX, 10f * Time.fixedDeltaTime);
        Vector3 sideMove = new Vector3(currentX * Time.fixedDeltaTime, 0f, 0f);

        // Combine movement
        Vector3 move = forwardMove + sideMove;
        Vector3 newPosition = playerRb.position + move;

        // Limit within boundaries
        newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);

        // Apply new position
        playerRb.MovePosition(newPosition);
    }

    // Input for left button press
    public void LeftDown() { isTurnLeft = true; }

    // Input for right button press
    public void RightDown() { isTurnRight = true; }

    // Input for left button release
    public void LeftUp() { isTurnLeft = false; }

    // Input for right button release
    public void RightUp() { isTurnRight = false; }

    // Detects collision with objects
    private void OnCollisionEnter(Collision collision)
    {
        // End game if hit fence
        if (collision.gameObject.tag == "Fence")
        {
            audioSource.PlayOneShot(gameOverClip);
            uiManager.gameOver();
        }
    }

    // Detects trigger events like coins
    private void OnTriggerEnter(Collider other)
    {
        // Pick up coin
        if (other.gameObject.tag == "Coin")
        {
            audioSource.PlayOneShot(coinClip);
            scoreManager.setTotalCoin(1);
            other.gameObject.SetActive(false);
            uiManager.displayCoinCount();
        }
    }
}
