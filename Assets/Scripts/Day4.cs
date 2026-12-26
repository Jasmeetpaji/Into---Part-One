using UnityEngine;
public class Day4GateTrigger : MonoBehaviour
{
    [Header("References")]
    public Dumpster dumpster;
    public WeatherCycle weatherCycle;
    public GameObject ghost;
    [Header("Settings")]
    public int requiredDay = 4;
    private bool sequenceTriggered = false;
    private void Start()
    {
        if (ghost != null)
            ghost.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;
        if (sequenceTriggered)
            return;
        if (dumpster == null || weatherCycle == null || ghost == null)
            return;
        if (weatherCycle.currentDay == requiredDay &&
            dumpster.trashWasDisposed)
        {
            TriggerGhost();
        }
    }
    private void TriggerGhost()
    {
        sequenceTriggered = true;
        ghost.SetActive(true);
        Debug.Log("DAY 4: THE GHOST HAS APPEARED!");
    }
}