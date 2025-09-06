using UnityEngine;

public class SnowfallEffect : MonoBehaviour
{
    public Transform skier;
    public float followDistance = 5f;
    void Start()
    {

    }

    void Update()
    {
        transform.position = new Vector3(
            skier.position.x,
            skier.position.y + followDistance,
            transform.position.z
            );
    }

}