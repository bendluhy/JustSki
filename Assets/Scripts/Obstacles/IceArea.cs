using UnityEngine;

public class IceZone : MonoBehaviour
{
    [Header("Ice Settings")]
    public float turnSpeedMultiplier = 0.5f; // lower = less turning control
    public float speedBoost = 1.5f;          // makes ice faster
    public float slideFactor = 0.2f;         // drifting effect

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerMovement player = other.GetComponent<PlayerMovement>();
        if (player != null)
        {
            player.turnSpeed = player.baseTurnSpeed * turnSpeedMultiplier;
            player.maxSpeed = player.baseMaxSpeed * speedBoost;
            player.isOnIce = true;
            player.slideFactor = slideFactor;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerMovement player = other.GetComponent<PlayerMovement>();
        if (player != null)
        {
            player.turnSpeed = player.baseTurnSpeed;
            player.maxSpeed = player.baseMaxSpeed;
            player.isOnIce = false;
            player.slideFactor = 0f;
        }
    }
}