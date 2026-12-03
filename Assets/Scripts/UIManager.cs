
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject overviewPanel;
    public GameObject interiorPanel;
    public GameObject zonePanel;
    public GameObject cctvPanel;

    public GameObject zoneIconsRoot;

    public void ShowOverview()
    {
        HideAll();

        overviewPanel.SetActive(true);

        // Hide zone icons in exterior view
        zoneIconsRoot.SetActive(false);
    }

    public void ShowInterior()
    {
        HideAll();

        //interiorPanel.SetActive(true);

        // Show zone icons in interior view
        zoneIconsRoot.SetActive(true);
    }

    public void ShowZone()
    {
        HideAll();

        zonePanel.SetActive(true);

        // Hide all zone icons
        zoneIconsRoot.SetActive(false);
    }

    public void ShowCCTV()
    {
        HideAll();

        cctvPanel.SetActive(true);

        zoneIconsRoot.SetActive(false);
    }

    public void HideAll()
    {
        overviewPanel.SetActive(false);
        interiorPanel.SetActive(false);
        zonePanel.SetActive(false);
        cctvPanel.SetActive(false);
    }
}
