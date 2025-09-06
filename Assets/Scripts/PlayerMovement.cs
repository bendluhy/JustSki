using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Speed Settings")]
    public float baseSpeed = 0f;
    public float maxSpeed = 10f;
    public float minSpeed = 0f;
    public float accelRate = 5f;      // governs how quickly we approach target
    public float decelRate = 4f;
    public float turnSpeed = 90f;
    public float maxTurnAngle = 60f;
    public float speedLossOnTurn = 0.3f;

    // Ice Settings – left for other scripts
    [HideInInspector] public bool isOnIce = false;
    [HideInInspector] public float slideFactor = 0f;
    [HideInInspector] public float baseTurnSpeed;
    [HideInInspector] public float baseMaxSpeed;

    [Header("Sprites")]
    public Sprite straightDownSprite;
    public Sprite slightlyTurnedDownSprite;
    public Sprite sharplyTurnedDownSprite;
    public Sprite perpendicularSprite;

    private SpriteRenderer sr;
    private float currentAngle = 0f;
    private float currentSpeed;
    private Vector2 moveInput;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        currentSpeed = baseSpeed;

        baseTurnSpeed = turnSpeed;   // store defaults for ice overrides
        baseMaxSpeed  = maxSpeed;
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void Update()
    {
        float horizontal = moveInput.x;
        float vertical   = Mathf.Clamp(moveInput.y, -1f, 1f);

        // ---------- Top-down: pressing DOWN (-1) means "forward" ----------
        float forward = -vertical;          // invert so down is +1 forward

        // --- Exponential-ish acceleration ---
        float t = Mathf.Pow(Mathf.Clamp01(forward), 2f);       // slow start, faster finish
        float targetSpeed = Mathf.Lerp(minSpeed, maxSpeed, t);

        // If not pushing "forward" at all, coast toward min
        if (forward <= 0f) targetSpeed = minSpeed;

        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, accelRate * Time.deltaTime);

        // --- Turning ---
        currentAngle += horizontal * turnSpeed * Time.deltaTime;

        // dynamic clamp for carving look
        float speedFactor = Mathf.Clamp01((maxSpeed - currentSpeed) / (maxSpeed - minSpeed));
        float dynamicMaxAngle = maxTurnAngle * (0.5f + 0.5f * speedFactor);
        currentAngle = Mathf.Clamp(currentAngle, -dynamicMaxAngle, dynamicMaxAngle);

        // --- Speed loss on turn ---
        float angleFactor = Mathf.Abs(currentAngle) / maxTurnAngle;
        float moveSpeed = currentSpeed * (1f - angleFactor * speedLossOnTurn);

        // --- Movement ---
        float angleRad = currentAngle * Mathf.Deg2Rad;
        Vector2 moveDir = new Vector2(Mathf.Sin(angleRad), -Mathf.Cos(angleRad));
        transform.Translate(moveDir * moveSpeed * Time.deltaTime, Space.World);

        // --- Ice sliding ---
        if (isOnIce && slideFactor > 0f)
        {
            transform.Translate(moveDir * moveSpeed * slideFactor * Time.deltaTime, Space.World);
        }

        // --- Sprite updates ---
        UpdateSprite(currentAngle, forward);
    }

    void UpdateSprite(float angle, float forward)
    {
        float absAngle = Mathf.Abs(angle);

        if (forward < 0.5f) // not really moving forward
        {
            sr.sprite = straightDownSprite;
            sr.flipX = false;
            return;
        }

        if (absAngle < 15f)
        {
            sr.sprite = slightlyTurnedDownSprite;
        }
        else if (absAngle < 40f)
        {
            sr.sprite = sharplyTurnedDownSprite;
        }
        else
        {
            sr.sprite = perpendicularSprite;
        }

        sr.flipX = angle < 0;
    }

    public float GetSpeed()
    {
        return currentSpeed;
    }
}
