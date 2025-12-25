using UnityEngine;

public class MovingRoads : MonoBehaviour
{
    Rigidbody rb;
    float speed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void SetSpeed(float s)
    {
        speed = s;
    }

    void FixedUpdate()
    {
        
    }
}