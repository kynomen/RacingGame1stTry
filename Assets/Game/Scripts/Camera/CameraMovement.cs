using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public GameObject player;
    Vector3 plyaerPosition;
    Vector3 offset;
    void Start()
    {
        offset = new Vector3(0f, 15f, -20f);
        plyaerPosition = player.transform.position;
    }

    void Update()
    {
        plyaerPosition = player.transform.position;
        transform.position = plyaerPosition + offset;
    }
}
