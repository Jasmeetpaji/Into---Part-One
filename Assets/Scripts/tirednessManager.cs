using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class TirednessSystem : MonoBehaviour
{
    [Header("Daily Settings")]
    public int maximumTrashPerDay = 3;
    public int trashCollectedToday = 0;
    [Header("Tiredness")]
    public float tiredness = 0f;
    public float maximumTiredness = 100f;
    [Header("Weather Cycle")]
    public WeatherCycle weatherCycle;
    [Header("UI")]
    public Slider tirednessBar;
    public TMP_Text tirednessPercentText;
    public TMP_Text tirednessMessageText;
    private int lastRecordedDay;
    private void Start()
    {
        if (weatherCycle != null)
            lastRecordedDay = weatherCycle.currentDay;
        UpdateUI();
        if (tirednessMessageText != null)
            tirednessMessageText.gameObject.SetActive(false);
    }
    private void Update()
    {
        if (weatherCycle != null &&
            weatherCycle.currentDay != lastRecordedDay)
        {
            ResetForNewDay();
        }
    }
    public bool CanPickUpTrash()
    {
        return trashCollectedToday < maximumTrashPerDay;
    }
    public bool RegisterTrashPickup()
    {
        if (!CanPickUpTrash())
            return false;
        trashCollectedToday++;
        tiredness = Mathf.Min(
            maximumTiredness,
            (float)trashCollectedToday / maximumTrashPerDay
                * maximumTiredness
        );
        UpdateUI();
        if (tiredness >= maximumTiredness)
        {
            ShowTirednessMessage();
        }
        Debug.Log("Trash collected today: " + trashCollectedToday);
        Debug.Log("Tiredness: " + tiredness);
        return true;
    }
    private void ShowTirednessMessage()
    {
        if (tirednessMessageText != null)
        {
            tirednessMessageText.text =
                "You're exhausted.\nYou should get some sleep.";
            tirednessMessageText.gameObject.SetActive(true);
        }
    }
    private void ResetForNewDay()
    {
        lastRecordedDay = weatherCycle.currentDay;
        trashCollectedToday = 0;
        tiredness = 0f;
        UpdateUI();
        if (tirednessMessageText != null)
            tirednessMessageText.gameObject.SetActive(false);
        Debug.Log("New day! Tiredness and trash limit reset.");
    }
    private void UpdateUI()
    {
        if (tirednessBar != null)
        {
            tirednessBar.maxValue = maximumTiredness;
            tirednessBar.value = tiredness;
        }
        if (tirednessPercentText != null)
        {
            tirednessPercentText.text =
                Mathf.RoundToInt(tiredness) + "%";
        }
    }
}