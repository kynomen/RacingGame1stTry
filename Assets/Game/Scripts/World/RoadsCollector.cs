using UnityEngine;

[CreateAssetMenu(fileName = "Road", menuName = "RoadData")]
public class RoadsCollector : ScriptableObject
{
    public GameObject roadPrefab;
    public Transform startPoint;
    public Transform endPoint;
}