using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    private WheelCollider[] wheelColliders = new WheelCollider[4];

    [SerializeField]
    private GameObject[] wheels = new GameObject[4];

    //Car Wheels indexes
    public enum Wheels
    {
        FrontLeft = 0,
        FrontRight = 1,
        RearLeft = 2,
        RearRight = 3
    }

    public float maxSpeed;
    public Vector2 playerInput;
    public Vector3 startPosition;
    void Start()
    {
        startPosition = new Vector3(0f,2f,0f);
        transform.position = startPosition; //move player car on startPosition at center of the scene
    }

    void Update()
    {
        Debug.Log(playerInput);
    }

    void FixedUpdate()
    {
        ApplyTorque();
    }

    public void OnMove(InputValue value)
    {
        playerInput = value.Get<Vector2>();
    }

    void ApplyTorque()
    {
        
    }
}
