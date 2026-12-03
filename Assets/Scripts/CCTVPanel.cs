using UnityEngine;
using TMPro;

public class CCTVPanel : MonoBehaviour
{
    public TMP_Text titleText;
    public TMP_Text cameraIDText;
    public TMP_Text cameraStatusText;

    public void UpdateCameraDetails(ZoneCameraAngle camera)
    {
        if (camera == null)
            return;

        titleText.text = camera.cameraName;
        cameraIDText.text = camera.cameraID;
        cameraStatusText.text = "Demo Mode";
    }
}