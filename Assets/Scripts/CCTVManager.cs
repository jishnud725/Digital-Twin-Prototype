using UnityEngine;

public class CCTVManager : MonoBehaviour
{
    public CameraController cameraController;
    public UIManager uiManager;
    public CCTVPanel cctvPanel;

    public void SelectCamera(ZoneCameraAngle camera)
    {
        if (camera == null)
            return;

        Quaternion rotation = Quaternion.Euler(
            camera.pitch,
            camera.yaw,
            0
        );

        cameraController.MoveToPosition(
            camera.cameraPosition.position,
            rotation
        );

        cctvPanel.UpdateCameraDetails(camera);

        uiManager.ShowCCTV();

        Debug.Log("ON_CameraFeed_CLICK: " + camera.cameraID);
    }
}