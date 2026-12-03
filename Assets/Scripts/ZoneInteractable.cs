
using UnityEngine;

public class ZoneInteractable : MonoBehaviour
{
    public ZoneInfo zoneInfo;
    public ZoneManager zoneManager;

    private void OnMouseDown()
    {
        zoneManager.SelectZone(zoneInfo);
    }
}
