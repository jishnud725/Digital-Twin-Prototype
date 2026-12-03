using UnityEngine;

public class ZoneCameraAngle : MonoBehaviour
{
    public string cameraID;
    public string cameraName;

    [Header("Camera Angle")]
    public float pitch;
    public float yaw;

    [Header("Camera Position")]
    public Transform cameraPosition;
}