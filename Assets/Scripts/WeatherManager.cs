
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using System.Collections;
using System.Globalization;

public class WeatherManager : MonoBehaviour
{
    public float latitude;
    public float longitude;

    public TMP_Text temperatureText;
    public TMP_Text humidityText;
    public TMP_Text conditionText;

    public float refreshInterval = 600f;

    [System.Serializable]
    public class CurrentWeather
    {
        public float temperature_2m;
        public float relative_humidity_2m;
        public int weather_code;
    }

    [System.Serializable]
    public class WeatherResponse
    {
        public CurrentWeather current;
    }

    void Start()
    {
        StartCoroutine(WeatherLoop());
    }

    IEnumerator WeatherLoop()
    {
        while (true)
        {
            yield return GetWeather();

            yield return new WaitForSeconds(
                refreshInterval
            );
        }
    }

    IEnumerator GetWeather()
    {
        string url =
            "https://api.open-meteo.com/v1/forecast" +
            "?latitude=" + latitude.ToString(
                CultureInfo.InvariantCulture
            ) +
            "&longitude=" + longitude.ToString(
                CultureInfo.InvariantCulture
            ) +
            "&current=temperature_2m,relative_humidity_2m,weather_code" +
            "&timezone=auto";

        using (UnityWebRequest request =
            UnityWebRequest.Get(url))
        {
            request.timeout = 15;

            yield return request.SendWebRequest();

            if (request.result ==
                UnityWebRequest.Result.Success)
            {
                WeatherResponse data =
                    JsonUtility.FromJson<WeatherResponse>(
                        request.downloadHandler.text
                    );

                if (data != null && data.current != null)
                {
                    DisplayWeather(data.current);
                }
            }
            else
            {
                Debug.LogWarning(
                    "Weather API Error: " + request.error
                );

                conditionText.text = "Weather unavailable";
            }
        }
    }

    void DisplayWeather(CurrentWeather weather)
    {
        temperatureText.text =
            weather.temperature_2m.ToString("F1") + " °C";

        humidityText.text =
            weather.relative_humidity_2m.ToString("F0") + "%";

        conditionText.text =
            GetWeatherCondition(weather.weather_code);
    }

    string GetWeatherCondition(int code)
    {
        if (code == 0)
            return "Clear Sky";

        if (code == 1 || code == 2)
            return "Partly Cloudy";

        if (code == 3)
            return "Overcast";

        if (code >= 45 && code <= 48)
            return "Fog";

        if (code >= 51 && code <= 67)
            return "Drizzle / Rain";

        if (code >= 71 && code <= 77)
            return "Snow";

        if (code >= 80 && code <= 82)
            return "Rain Showers";

        if (code >= 95)
            return "Thunderstorm";

        return "Unknown";
    }
}
