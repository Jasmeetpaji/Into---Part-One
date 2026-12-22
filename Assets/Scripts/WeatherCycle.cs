using UnityEngine;
using TMPro;
using System;
public class WeatherCycle : MonoBehaviour
{
    public enum TimeOfDay
    {
        Morning,
        Evening,
        Night
    }
    [Header("Time Settings")]
    [Range(0, 23)]
    public float currentHour = 8f;
    public int currentDay = 1;
    [Header("Time Speed")]
    public float minutesPerSecond = 1f;
    [Header("Lighting")]
    public Light directionalLight;
    public float morningLightIntensity = 1.2f;
    public float eveningLightIntensity = 0.6f;
    public float nightLightIntensity = 0.15f;
    [Header("Skyboxes")]
    public Material morningSkybox;
    public Material eveningSkybox;
    public Material nightSkybox;
    [Header("UI")]
    public TMP_Text timeText;
    public TMP_Text dayText;
    [Header("Current State")]
    public TimeOfDay currentWeather;
    private void Start()
    {
        UpdateWeather();
        UpdateUI();
    }
    private void Update()
    {
        currentHour +=
            (minutesPerSecond / 60f) *
            Time.deltaTime;
        if (currentHour >= 24f)
        {
            currentHour -= 24f;
            currentDay++;
        }
        UpdateWeather();
        UpdateUI();
    }
    public void AdvanceTime(float hours)
    {
        if (hours <= 0f)
            return;
        currentHour += hours;
        while (currentHour >= 24f)
        {
            currentHour -= 24f;
            currentDay++;
        }
        UpdateWeather();
        UpdateUI();
        Debug.Log(
            "Time advanced! Current day: " +
            currentDay +
            " Current hour: " +
            currentHour
        );
    }
    void UpdateWeather()
    {
        TimeOfDay newTime;
        if (currentHour >= 6f && currentHour < 17f)
        {
            newTime = TimeOfDay.Morning;
        }
        else if (currentHour >= 17f && currentHour < 20f)
        {
            newTime = TimeOfDay.Evening;
        }
        else
        {
            newTime = TimeOfDay.Night;
        }
        currentWeather = newTime;
        switch (currentWeather)
        {
            case TimeOfDay.Morning:
                SetLighting(
                    morningSkybox,
                    morningLightIntensity,
                    new Color(1f, 0.93f, 0.8f)
                );
                break;
            case TimeOfDay.Evening:
                SetLighting(
                    eveningSkybox,
                    eveningLightIntensity,
                    new Color(1f, 0.55f, 0.3f)
                );
                break;
            case TimeOfDay.Night:
                SetLighting(
                    nightSkybox,
                    nightLightIntensity,
                    new Color(0.35f, 0.4f, 0.65f)
                );
                break;
        }
    }
    void SetLighting(
        Material skybox,
        float intensity,
        Color lightColor)
    {
        if (skybox != null)
        {
            RenderSettings.skybox = skybox;
            DynamicGI.UpdateEnvironment();
        }
        if (directionalLight != null)
        {
            directionalLight.intensity = intensity;
            directionalLight.color = lightColor;
        }
    }
    void UpdateUI()
    {
        if (timeText != null)
        {
            int hour = Mathf.FloorToInt(currentHour);
            int minute = Mathf.FloorToInt(
                (currentHour - hour) * 60f
            );
            string period = hour >= 12 ? "PM" : "AM";
            int displayHour = hour % 12;
            if (displayHour == 0)
                displayHour = 12;
            timeText.text =
                displayHour.ToString("00") + ":" +
                minute.ToString("00") + " " +
                period;
        }
        if (dayText != null)
        {
            dayText.text = "DAY " + currentDay;
        }
    }
}