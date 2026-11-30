using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Roll-a-Ball player. Modifications added on top of the course project:
//  - Jump with Space
//  - Speed boost from SpeedBoostPad
//  - Countdown timer with win / time's up states
//  - Restart with R or the UI button
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 10f;
    public float maxHorizontalSpeed = 14f;
    public float jumpForce = 6.5f;
    public float groundCheckOffset = 0.45f;
    public float groundCheckRadius = 0.22f;

    [Header("Game")]
    public float timeLimit = 45f;
    public int totalPickUps = 12;

    [Header("UI")]
    public TextMeshProUGUI countText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI boostText;
    public TextMeshProUGUI resultText;
    public GameObject winTextObject;

    private Rigidbody rb;
    private Collider ownCollider;
    private float movementX;
    private float movementY;
    private int count;
    private float timeRemaining;
    private bool gameEnded;
    private float activeSpeedMultiplier = 1f;
    private float boostTimeRemaining;
    private int groundContacts;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        ownCollider = GetComponent<Collider>();

        count = 0;
        timeRemaining = timeLimit;
        gameEnded = false;

        if (totalPickUps <= 0)
        {
            totalPickUps = GameObject.FindGameObjectsWithTag("PickUp").Length;
        }

        if (winTextObject != null) winTextObject.SetActive(false);

        SetCountText();
        UpdateTimerUI();
        UpdateBoostUI();
    }

    // Called by PlayerInput (Send Messages).
    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    // Called by PlayerInput (Send Messages).
    void OnJump(InputValue jumpValue)
    {
        if (gameEnded || !jumpValue.isPressed || !IsGrounded()) return;

        Vector3 v = rb.linearVelocity;
        if (v.y < 0f) rb.linearVelocity = new Vector3(v.x, 0f, v.z);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    bool IsGrounded()
    {
        if (groundContacts > 0) return true;

        Collider[] hits = Physics.OverlapSphere(
            transform.position + Vector3.down * groundCheckOffset,
            groundCheckRadius,
            ~0,
            QueryTriggerInteraction.Ignore);

        foreach (Collider hit in hits)
        {
            if (hit != ownCollider) return true;
        }
        return false;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (HasGroundContact(collision)) groundContacts++;
    }

    void OnCollisionExit(Collision collision)
    {
        groundContacts = Mathf.Max(0, groundContacts - 1);
    }

    bool HasGroundContact(Collision collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f) return true;
        }
        return false;
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartGame();
            return;
        }

        if (gameEnded) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndGame(false);
        }

        if (boostTimeRemaining > 0f)
        {
            boostTimeRemaining -= Time.deltaTime;
            if (boostTimeRemaining <= 0f)
            {
                boostTimeRemaining = 0f;
                activeSpeedMultiplier = 1f;
            }
        }

        UpdateTimerUI();
        UpdateBoostUI();
    }

    void FixedUpdate()
    {
        if (gameEnded)
        {
            rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, Time.fixedDeltaTime * 6f);
            return;
        }

        Vector3 movement = new Vector3(movementX, 0f, movementY);
        rb.AddForce(movement * (speed * activeSpeedMultiplier));

        // Keep the ball controllable by limiting horizontal speed.
        Vector3 v = rb.linearVelocity;
        Vector3 horizontal = new Vector3(v.x, 0f, v.z);
        float limit = maxHorizontalSpeed * activeSpeedMultiplier;
        if (horizontal.magnitude > limit)
        {
            horizontal = horizontal.normalized * limit;
            rb.linearVelocity = new Vector3(horizontal.x, v.y, horizontal.z);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (gameEnded) return;

        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();

            if (count >= totalPickUps) EndGame(true);
        }
    }

    public void ApplySpeedBoost(float multiplier, float duration, float forwardImpulse)
    {
        if (gameEnded) return;

        activeSpeedMultiplier = Mathf.Max(activeSpeedMultiplier, multiplier);
        boostTimeRemaining = Mathf.Max(boostTimeRemaining, duration);

        Vector3 dir = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (dir.sqrMagnitude < 0.01f) dir = new Vector3(movementX, 0f, movementY);
        if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
        rb.AddForce(dir.normalized * forwardImpulse, ForceMode.Impulse);

        UpdateBoostUI();
    }

    void EndGame(bool won)
    {
        gameEnded = true;
        if (winTextObject != null) winTextObject.SetActive(true);

        if (resultText != null)
        {
            if (won)
            {
                resultText.text = "You Win!\nTime Left: " + timeRemaining.ToString("F1") + "s";
                resultText.color = new Color(0.45f, 0.95f, 0.55f);
            }
            else
            {
                resultText.text = "Time's Up!\nCollected: " + count + " / " + totalPickUps;
                resultText.color = new Color(1f, 0.45f, 0.4f);
            }
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void SetCountText()
    {
        if (countText != null) countText.text = "Count: " + count + " / " + totalPickUps;
    }

    void UpdateTimerUI()
    {
        if (timerText == null) return;

        timerText.text = "Time: " + timeRemaining.ToString("F1") + "s";
        if (timeRemaining <= 5f) timerText.color = new Color(1f, 0.35f, 0.3f);
        else if (timeRemaining <= 10f) timerText.color = new Color(1f, 0.75f, 0.2f);
        else timerText.color = Color.white;
    }

    void UpdateBoostUI()
    {
        if (boostText == null) return;

        boostText.text = boostTimeRemaining > 0f
            ? "SPEED BOOST! " + boostTimeRemaining.ToString("F1") + "s"
            : "";
    }
}
