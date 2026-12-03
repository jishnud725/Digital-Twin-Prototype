
using UnityEngine;

public class RoofController : MonoBehaviour
{
    public Animator roofAnimator;

    public CameraController cameraController;
    public UIManager uiManager;

    public Transform interiorCameraTarget;
    public Transform exteriorCameraTarget;

    private bool isOpen = false;

    public void OpenRoof()
    {
        if (isOpen)
            return;

        isOpen = true;

        roofAnimator.Play("RoofAnimationOpen");

        cameraController.MoveTo(interiorCameraTarget);

        uiManager.ShowInterior();
    }

    public void CloseRoof()
    {
        if (!isOpen)
            return;

        isOpen = false;

        roofAnimator.Play("RoofAnimationClose");

        cameraController.MoveTo(exteriorCameraTarget);

        uiManager.ShowOverview();
    }

    public void GoHome()
    {
        CloseRoof();
    }
}
