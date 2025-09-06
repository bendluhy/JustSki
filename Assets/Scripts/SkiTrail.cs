using UnityEngine;

public class SkiTrail : MonoBehaviour
{
    public TrailRenderer l_trail;
    public TrailRenderer r_trail;

    [Header("Speed Settings")]
    public float minTrailSpeed;
    public float fireTrailMinSpeed;
    public PlayerMovement player;

    [Header("Trail Colors")]
    public Gradient normalGradient;
    public Gradient fireGradient;

    private bool fireActive = false;

    void Update()
    {
        float speed = player.GetSpeed();

        // Enable/disable trails based on min speed
        bool enableTrails = speed >= minTrailSpeed;
        

        // Fire trail logic
        
        if (speed >= fireTrailMinSpeed && !fireActive)
        {
            // Switch to fire gradient (red → yellow)
            l_trail.colorGradient = fireGradient;
            r_trail.colorGradient = fireGradient;
            fireActive = true;
        }
        else if (speed < fireTrailMinSpeed && fireActive)
        {
            // Switch back to normal gradient
            l_trail.colorGradient = normalGradient;
            r_trail.colorGradient = normalGradient;
            fireActive = false;
        }
        
        //perform last ice override
        if(player.isOnIce)
        {
            l_trail.emitting = false;
            r_trail.emitting = false;
        }
        else if(enableTrails)
        {
            l_trail.emitting = true;
            r_trail.emitting = true;
        }
        else
        {
            l_trail.emitting = false;
            r_trail.emitting = false;
        }
    }
}