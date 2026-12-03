
using UnityEngine;

public class ZoneManager : MonoBehaviour
{
    public CameraController cameraController;
    public UIManager uiManager;

    public ZoneUI zoneUI;

    public Transform interiorCameraTarget;
    public Transform exteriorCameraTarget;

    public void SelectZone(ZoneInfo zone)
    {
        if (zone == null)
            return;

        cameraController.MoveTo(zone.cameraTarget);

        zoneUI.UpdateZoneUI(zone);

        uiManager.ShowZone();
    }

    // Return from Zone to Interior
    public void BackToInterior()
    {
        cameraController.MoveTo(interiorCameraTarget);

        uiManager.ShowInterior();
    }

    // Return directly to Exterior
    public void GoHome()
    {
        cameraController.MoveTo(exteriorCameraTarget);

        uiManager.ShowOverview();
    }
}
