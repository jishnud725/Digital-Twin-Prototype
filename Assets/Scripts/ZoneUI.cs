
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ZoneUI : MonoBehaviour
{
    public TMP_Text zoneNameText;
    public TMP_Text footfallText;
    public TMP_Text occupancyText;
    public TMP_Text peakHoursText;

    public TMP_Text temperatureText;
    public TMP_Text humidityText;

    public Slider occupancySlider;

    public void UpdateZoneUI(ZoneInfo zone)
    {
        zoneNameText.text = zone.zoneName;

        footfallText.text =
            zone.currentFootfall.ToString();

        occupancyText.text =
            zone.occupancy.ToString("F0") + "%";

        peakHoursText.text =
            zone.peakHours;

        temperatureText.text =
            zone.temperature.ToString("F1") + " °C";

        humidityText.text =
            zone.humidity.ToString("F0") + "%";

        //occupancySlider.value =
            //zone.occupancy / 100f;
    }
}
    