using UnityEngine;
public class WeatherCycle : MonoBehaviour
{
    [Header("Skyboxes")]
    public Material morningSkybox;
    public Material eveningSkybox;
    public Material nightSkybox;
    [Header("Cycle Settings")]
    public float morningDuration = 120f;
    public float eveningDuration = 60f;
    public float nightDuration = 120f;
    [Header("Lighting")]
    public Light sun;
    public Color morningLight = new Color(1f, 0.95f, 0.85f);
    public Color eveningLight = new Color(1f, 0.55f, 0.3f);
    public Color nightLight = new Color(0.2f, 0.25f, 0.45f);
    public float morningIntensity = 1.2f;
    public float eveningIntensity = 0.6f;
    public float nightIntensity = 0.15f;
    private float timer = 0f;
    private int currentPhase = 0;
    void Start()
    {
        SetMorning();
    }
    void Update()
    {
        timer += Time.deltaTime;
        if (currentPhase == 0 && timer >= morningDuration)
        {
            timer = 0f;
            currentPhase = 1;
            SetEvening();
        }
        else if (currentPhase == 1 && timer >= eveningDuration)
        {
            timer = 0f;
            currentPhase = 2;
            SetNight();
        }
        else if (currentPhase == 2 && timer >= nightDuration)
        {
            timer = 0f;
            currentPhase = 0;
            SetMorning();
        }
    }
    void SetMorning()
    {
        RenderSettings.skybox = morningSkybox;
        RenderSettings.ambientLight = morningLight;
        if (sun != null)
        {
            sun.color = morningLight;
            sun.intensity = morningIntensity;
            sun.transform.rotation = Quaternion.Euler(45f, 0f, 0f);
        }
        DynamicGI.UpdateEnvironment();
        Debug.Log("Morning started!");
    }
    void SetEvening()
    {
        RenderSettings.skybox = eveningSkybox;
        RenderSettings.ambientLight = eveningLight;
        if (sun != null)
        {
            sun.color = eveningLight;
            sun.intensity = eveningIntensity;
            sun.transform.rotation = Quaternion.Euler(10f, 180f, 0f);
        }
        DynamicGI.UpdateEnvironment();
        Debug.Log("Evening started!");
    }
    void SetNight()
    {
        RenderSettings.skybox = nightSkybox;
        RenderSettings.ambientLight = nightLight;
        if (sun != null)
        {
            sun.color = nightLight;
            sun.intensity = nightIntensity;
            sun.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
        }
        DynamicGI.UpdateEnvironment();
        Debug.Log("Night started!");
    }
}