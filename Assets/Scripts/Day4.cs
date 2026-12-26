using System.Collections;
using UnityEngine;
using TMPro;
public class Day4GateTrigger : MonoBehaviour
{
    [Header("Game References")]
    public Dumpster dumpster;
    public WeatherCycle weatherCycle;
    public TirednessSystem tirednessSystem;
    [Header("Ghost")]
    public GameObject ghost;
    [Header("Camera")]
    public Transform playerCamera;
    public Transform ghostWindowLookTarget;
    public Behaviour cameraLookController;
    public float cameraTurnSpeed = 2f;
    [Header("Player Movement")]
    public Behaviour playerMovement;
    [Header("Dialogue UI")]
    public TMP_Text eventText;
    [Header("Dialogue Messages")]
    public string firstMessage =
        "WHAT THE HELL IS THAT?!";
    public string secondMessage =
        "I'm getting out of this house. I don't care about the money!";
    public string escapeMessage =
        "GET IN YOUR CAR AND RUN!";
    [Header("Message Durations")]
    public float firstMessageDuration = 3f;
    public float secondMessageDuration = 4f;
    [Header("Panic Audio")]
    public AudioSource panicAudioSource;
    [Header("Sequence Settings")]
    public float delayBeforeDialogue = 1f;
    [Header("Sequence Status")]
    public bool SequenceHasFinished { get; private set; }
    private bool sequenceTriggered = false;
    private void Start()
    {
        SequenceHasFinished = false;
        if (ghost != null)
            ghost.SetActive(false);
        if (eventText != null)
            eventText.gameObject.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;
        if (sequenceTriggered)
            return;
        if (dumpster == null ||
            weatherCycle == null ||
            tirednessSystem == null ||
            ghost == null)
        {
            Debug.LogError(
                "Day4GateTrigger: One or more game references are missing!"
            );
            return;
        }
        if (weatherCycle.currentDay == 4 &&
            tirednessSystem.IsExhausted &&
            dumpster.trashWasDisposed)
        {
            sequenceTriggered = true;
            StartCoroutine(GhostSequence());
        }
    }
    private IEnumerator GhostSequence()
    {
        ghost.SetActive(true);
        if (playerMovement != null)
            playerMovement.enabled = false;
        if (cameraLookController != null)
            cameraLookController.enabled = false;
        if (playerCamera != null &&
            ghostWindowLookTarget != null)
        {
            yield return StartCoroutine(LookAtGhostWindow());
        }
        else
        {
            Debug.LogWarning(
                "Player Camera or Ghost Window Look Target is missing!"
            );
        }
        yield return new WaitForSeconds(delayBeforeDialogue);
        if (panicAudioSource != null)
            panicAudioSource.Play();
        yield return StartCoroutine(
            ShowMessage(firstMessage, firstMessageDuration)
        );
        yield return StartCoroutine(
            ShowMessage(secondMessage, secondMessageDuration)
        );
        if (eventText != null)
        {
            eventText.text = escapeMessage;
            eventText.gameObject.SetActive(true);
        }
        SequenceHasFinished = true;
        Debug.Log("Ghost sequence finished! The car is now accessible.");
    }
    private IEnumerator LookAtGhostWindow()
    {
        Vector3 direction =
            ghostWindowLookTarget.position -
            playerCamera.position;
        if (direction.sqrMagnitude < 0.001f)
            yield break;
        Quaternion targetRotation =
            Quaternion.LookRotation(direction);
        while (Quaternion.Angle(
            playerCamera.rotation,
            targetRotation) > 0.5f)
        {
            playerCamera.rotation = Quaternion.Slerp(
                playerCamera.rotation,
                targetRotation,
                cameraTurnSpeed * Time.deltaTime
            );
            yield return null;
        }
        playerCamera.rotation = targetRotation;
    }
    private IEnumerator ShowMessage(
        string message,
        float duration)
    {
        if (eventText == null)
            yield break;
        eventText.text = message;
        eventText.gameObject.SetActive(true);
        yield return new WaitForSeconds(duration);
        eventText.gameObject.SetActive(false);
    }
}