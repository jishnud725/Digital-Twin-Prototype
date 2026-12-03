
using UnityEngine;

public class ZoneInfo : MonoBehaviour
{
    public string zoneName;

    [Header("Camera")]
    public Transform cameraTarget;

    [Header("Zone Information")]
    public int currentFootfall;
    public int maximumCapacity;

    [Range(0, 100)]
    public float occupancy;

    public string peakHours;

    [Header("Environmental Data")]
    public float temperature;
    public float humidity;
}
