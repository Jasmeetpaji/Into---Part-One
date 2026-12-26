using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class BedSleep : MonoBehaviour
{
    [Header("Player References")]
    public GameObject player;
    public Behaviour playerMovement;
    public CharacterController characterController;
    [Header("Interaction UI")]
    public TMP_Text interactionText;
    [Header("Black Screen")]
    public CanvasGroup blackScreen;
    [Header("Sleep Settings")]
    public float sleepDuration = 2f;
    public float fadeDuration = 1f;
    [Header("Weather System")]
    public WeatherCycle weatherCycle;
    [Header("Tiredness System")]
    public TirednessSystem tirednessSystem;
    private bool playerNearby = false;
    private bool isSleeping = false;
    private void Start()
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (blackScreen != null)
        {
            blackScreen.alpha = 0f;
            blackScreen.gameObject.SetActive(true);
        }
    }
    private void Update()
    {
        if (!playerNearby || isSleeping)
            return;
        if (interactionText == null)
            return;
        if (tirednessSystem == null)
        {
            interactionText.text = "Sleep system is not connected!";
            interactionText.gameObject.SetActive(true);
            return;
        }
        if (!tirednessSystem.IsExhausted)
        {
            interactionText.text =
                "You're not tired enough to sleep yet.";
            interactionText.gameObject.SetActive(true);
            return;
        }
        interactionText.text = "Press E to sleep";
        interactionText.gameObject.SetActive(true);
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (weatherCycle == null)
            {
                Debug.LogError("WeatherCycle is not assigned!");
                return;
            }
            StartCoroutine(Sleep());
        }
    }
    private IEnumerator Sleep()
    {
        isSleeping = true;
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (playerMovement != null)
            playerMovement.enabled = false;
        if (characterController != null)
            characterController.enabled = false;
        yield return StartCoroutine(FadeScreen(1f));
        yield return new WaitForSecondsRealtime(sleepDuration);
        float hoursUntilNextMorning =
            24f - weatherCycle.currentHour + 8f;
        weatherCycle.AdvanceTime(hoursUntilNextMorning);
        Debug.Log("Player woke up on Day " +
                  weatherCycle.currentDay +
                  " at 8:00 AM.");
        if (characterController != null)
            characterController.enabled = true;
        if (playerMovement != null)
            playerMovement.enabled = true;
        yield return StartCoroutine(FadeScreen(0f));
        isSleeping = false;
    }
    private IEnumerator FadeScreen(float targetAlpha)
    {
        if (blackScreen == null)
            yield break;
        blackScreen.gameObject.SetActive(true);
        while (!Mathf.Approximately(
            blackScreen.alpha, targetAlpha))
        {
            blackScreen.alpha = Mathf.MoveTowards(
                blackScreen.alpha,
                targetAlpha,
                Time.unscaledDeltaTime / fadeDuration
            );
            yield return null;
        }
        blackScreen.alpha = targetAlpha;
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