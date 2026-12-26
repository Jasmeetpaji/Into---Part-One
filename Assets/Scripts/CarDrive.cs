using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;
public class CarEscape : MonoBehaviour
{
    [Header("Interaction")]
    public TMP_Text interactionText;
    public string drivePrompt = "Press E to drive the car";
    [Header("Ghost Requirement")]
    public Day4GateTrigger ghostSequence;
    [Header("Ending Screen")]
    public Image blackScreen;
    public TMP_Text endingText;
    public string endingMessage = "ONTO PART ONE";
    [Header("Engine Audio")]
    public AudioSource engineAudio;
    [Header("Settings")]
    public float engineAudioDelay = 1.5f;
    private bool playerNearby = false;
    private bool endingStarted = false;
    private void Start()
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (blackScreen != null)
        {
            blackScreen.gameObject.SetActive(true);
            Color color = blackScreen.color;
            color.a = 0f;
            blackScreen.color = color;
        }
        if (endingText != null)
            endingText.gameObject.SetActive(false);
        if (engineAudio != null)
            engineAudio.Stop();
    }
    private void Update()
    {
        if (!playerNearby || endingStarted)
            return;
        if (ghostSequence == null ||
            !ghostSequence.SequenceHasFinished)
        {
            if (interactionText != null)
                interactionText.gameObject.SetActive(false);
            return;
        }
        if (interactionText != null)
        {
            interactionText.text = drivePrompt;
            interactionText.gameObject.SetActive(true);
        }
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            StartCoroutine(EndGame());
        }
    }
    private IEnumerator EndGame()
    {
        endingStarted = true;
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (blackScreen != null)
        {
            blackScreen.gameObject.SetActive(true);
            Color color = blackScreen.color;
            color.a = 1f;
            blackScreen.color = color;
        }
        if (engineAudio != null)
            engineAudio.Play();
        yield return new WaitForSeconds(engineAudioDelay);
        if (endingText != null)
        {
            endingText.text = endingMessage;
            endingText.gameObject.SetActive(true);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNearby = true;
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            if (interactionText != null)
                interactionText.gameObject.SetActive(false);
        }
    }
}