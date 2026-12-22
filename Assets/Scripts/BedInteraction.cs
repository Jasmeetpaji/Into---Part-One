using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;
public class BedSleep : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public Behaviour playerMovement;
    public CharacterController characterController;
    [Header("Sleep Settings")]
    public float hoursToSkip = 8f;
    public float sleepDuration = 2f;
    [Header("Interaction UI")]
    public TMP_Text interactionText;
    [Header("Black Screen")]
    public Image blackScreen;
    public float fadeDuration = 1f;
    [Header("Day Night Cycle")]
    public WeatherCycle weatherCycle;
    private bool playerNearby;
    private bool isSleeping;
    void Start()
    {
        HideText();
        if (blackScreen != null)
        {
            blackScreen.gameObject.SetActive(true);
            blackScreen.color = new Color(0, 0, 0, 0);
        }
    }
    void Update()
    {
        if (isSleeping || !playerNearby)
        {
            HideText();
            return;
        }
        if (interactionText != null)
        {
            interactionText.text = "Press E to sleep";
            interactionText.gameObject.SetActive(true);
        }
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            StartCoroutine(Sleep());
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (IsPlayer(other))
            playerNearby = true;
    }
    void OnTriggerExit(Collider other)
    {
        if (IsPlayer(other))
        {
            playerNearby = false;
            HideText();
        }
    }
    bool IsPlayer(Collider other)
    {
        return player != null &&
            (other.transform == player ||
             other.transform.IsChildOf(player));
    }
    void HideText()
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }
    IEnumerator Sleep()
    {
        if (weatherCycle == null)
        {
            Debug.LogError("Assign your WeatherCycle!");
            yield break;
        }
        isSleeping = true;
        HideText();
        if (playerMovement != null)
            playerMovement.enabled = false;
        if (characterController != null)
            characterController.enabled = false;
        yield return StartCoroutine(Fade(1));
        yield return new WaitForSecondsRealtime(sleepDuration);
        weatherCycle.AdvanceTime(hoursToSkip);
        yield return StartCoroutine(Fade(0));
        if (characterController != null)
            characterController.enabled = true;
        if (playerMovement != null)
            playerMovement.enabled = true;
        isSleeping = false;
        playerNearby = false;
        HideText();
        Debug.Log("Player woke up after sleeping for 8 hours!");
    }
    IEnumerator Fade(float targetAlpha)
    {
        if (blackScreen == null)
        {
            Debug.LogError("Assign your Black Screen Image!");
            yield break;
        }
        float startAlpha = blackScreen.color.a;
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                timer / fadeDuration
            );
            blackScreen.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        blackScreen.color = new Color(0, 0, 0, targetAlpha);
    }
}