using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class Dumpster : MonoBehaviour
{
    [Header("Player")]
    public TrashInventory playerInventory;
    public TirednessSystem tirednessSystem;
    [Header("Interaction UI")]
    public TMP_Text interactionText;
    [Header("Black Screen")]
    public CanvasGroup blackScreenGroup;
    public TMP_Text eventMessageText;
    [Header("Messages")]
    public string normalThrowMessage =
        "You threw the trash away.\nThe house is a little cleaner now.";
    public string exhaustedMessage =
        "You're exhausted.\nYou should get some rest.";
    [Header("Settings")]
    public float fadeSpeed = 2f;
    public float messageDuration = 2.5f;
    [Header("Ending Trigger Information")]
    public bool trashWasDisposed = false;
    private bool playerNearby = false;
    private bool isThrowing = false;
    private void Start()
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (eventMessageText != null)
            eventMessageText.gameObject.SetActive(false);
        if (blackScreenGroup != null)
        {
            blackScreenGroup.alpha = 0f;
            blackScreenGroup.gameObject.SetActive(true);
        }
        trashWasDisposed = false;
    }
    private void Update()
    {
        if (!playerNearby || isThrowing)
            return;
        if (playerInventory == null || interactionText == null)
            return;
        if (playerInventory.HasTrash())
        {
            interactionText.gameObject.SetActive(true);
            interactionText.text = "Press E to throw away trash";
            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                StartCoroutine(ThrowTrash());
            }
        }
        else
        {
            interactionText.gameObject.SetActive(false);
        }
    }
    private IEnumerator ThrowTrash()
    {
        isThrowing = true;
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        playerInventory.ThrowAwayTrash();
        trashWasDisposed = true;
        string messageToShow = normalThrowMessage;
        if (tirednessSystem != null &&
            tirednessSystem.IsExhausted)
        {
            messageToShow = exhaustedMessage;
        }
        if (blackScreenGroup != null)
        {
            blackScreenGroup.gameObject.SetActive(true);
            if (eventMessageText != null)
            {
                eventMessageText.text = messageToShow;
                eventMessageText.gameObject.SetActive(true);
            }
            yield return StartCoroutine(FadeScreen(1f));
            yield return new WaitForSeconds(messageDuration);
            yield return StartCoroutine(FadeScreen(0f));
            if (eventMessageText != null)
                eventMessageText.gameObject.SetActive(false);
        }
        isThrowing = false;
    }
    private IEnumerator FadeScreen(float targetAlpha)
    {
        if (blackScreenGroup == null)
            yield break;
        while (!Mathf.Approximately(
            blackScreenGroup.alpha, targetAlpha))
        {
            blackScreenGroup.alpha = Mathf.MoveTowards(
                blackScreenGroup.alpha,
                targetAlpha,
                fadeSpeed * Time.deltaTime
            );
            yield return null;
        }
        blackScreenGroup.alpha = targetAlpha;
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