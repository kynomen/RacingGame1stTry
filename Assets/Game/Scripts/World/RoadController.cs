using UnityEngine;
using Random = System.Random;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class RoadController : MonoBehaviour
{
    [SerializeField]
    private RoadsCollector[] roads;
    private List<GameObject> usedRoads;
    GameObject instantiatedRoad;
    float roadOffset;
    Vector3 startPoint;
    Vector3 endPoint;
    Vector3 offsetScale = new Vector3 (9f, 9f, 9f);
    void Start()
    {
        
        instantiatedRoad = roads[0].roadPrefab;
        instantiatedRoad.transform.localScale += offsetScale;
        Instantiate(instantiatedRoad, new Vector3(0f,0f,0f), Quaternion.identity);
    }

    
    void Update()
    {
        
    }
}
