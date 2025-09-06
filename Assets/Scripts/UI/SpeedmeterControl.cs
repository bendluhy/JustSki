using UnityEngine;
using UnityEngine.UI;

public class SpeedmeterControl : MonoBehaviour
{
    public PlayerMovement player;
    public Image pointerImage;
    [Header("Pointer Settings")]
    public float minZ;
    public float maxZ;
    
    private float player_speed;
    private float rotation;
    private float normalized;
    void Start()
    {
        
    }

    void Update()
    {
        player_speed = player.GetSpeed();
        normalized = Mathf.Clamp01(player_speed / player.maxSpeed);
        rotation =  Mathf.Lerp(minZ, maxZ, normalized);
        pointerImage.rectTransform.localRotation = Quaternion.Lerp(pointerImage.rectTransform.localRotation, Quaternion.Euler(0,0,rotation), Time.deltaTime * 5f);

    }
}
