using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
public class Dumpster : MonoBehaviour
{
    [Header("Player")]
    public TrashInventory playerInventory;
    [Header("Interaction UI")]
    public TMP_Text interactionText;
    [Header("Black Screen")]
    public CanvasGroup blackScreenGroup;
    public TMP_Text eventMessageText;
    [Header("Message Settings")]
    public string throwMessage =
        "You threw the trash away.\n\nThe house is a little cleaner now.";
    public float fadeSpeed = 2f;
    public float messageDuration = 2.5f;
    private bool playerNearby = false;
    private bool isThrowing = false;
    private void Start()
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (blackScreenGroup != null)
        {
            blackScreenGroup.alpha = 0f;
            blackScreenGroup.gameObject.SetActive(true);
        }
    }
    private void Update()
    {
        if (!playerNearby || isThrowing)
            return;
        if (playerInventory == null)
            return;
        if (playerInventory.HasTrash())
        {
            if (interactionText != null)
            {
                interactionText.gameObject.SetActive(true);
                interactionText.text = "Press E to throw away trash";
            }
            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                StartCoroutine(ThrowTrash());
            }
        }
        else
        {
            if (interactionText != null)
            {
                interactionText.gameObject.SetActive(true);
                interactionText.text = "You aren't carrying any trash.";
            }
        }
    }
    private IEnumerator ThrowTrash()
    {
        isThrowing = true;
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        playerInventory.ThrowAwayTrash();
        if (blackScreenGroup != null)
        {
            blackScreenGroup.gameObject.SetActive(true);
            if (eventMessageText != null)
                eventMessageText.text = throwMessage;
            yield return StartCoroutine(FadeScreen(1f));
            yield return new WaitForSeconds(messageDuration);
            yield return StartCoroutine(FadeScreen(0f));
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