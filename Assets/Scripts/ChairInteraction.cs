using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;
public class ChairInteraction : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public Behaviour playerMovement;
    public CharacterController characterController;
    [Header("Chair Position")]
    public Transform sitPoint;
    [Header("Interaction UI")]
    public TMP_Text interactionText;
    [Header("Black Screen")]
    public Image blackScreen;
    public float fadeDuration = 1f;
    private bool playerNearby;
    private bool isSitting;
    private bool isFading;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    void Start()
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (blackScreen != null)
        {
            blackScreen.gameObject.SetActive(true);
            blackScreen.color = new Color(0, 0, 0, 0);
        }
    }
    void Update()
    {
        if (isFading)
            return;
        if (playerNearby || isSitting)
        {
            if (interactionText != null)
            {
                interactionText.gameObject.SetActive(true);
                interactionText.text = isSitting
                    ? "Press E to stand"
                    : "Press E to sit";
            }
            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                if (isSitting)
                    StartCoroutine(StandUp());
                else
                    StartCoroutine(SitDown());
            }
        }
        else
        {
            if (interactionText != null)
                interactionText.gameObject.SetActive(false);
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (player != null &&
            (other.transform == player ||
             other.transform.IsChildOf(player)))
        {
            playerNearby = true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (player != null &&
            (other.transform == player ||
             other.transform.IsChildOf(player)))
        {
            playerNearby = false;
            if (!isSitting && interactionText != null)
                interactionText.gameObject.SetActive(false);
        }
    }
    IEnumerator SitDown()
    {
        if (sitPoint == null || player == null)
        {
            Debug.LogError("Assign the Player and Sit Point!");
            yield break;
        }
        isFading = true;
        originalPosition = player.position;
        originalRotation = player.rotation;
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (playerMovement != null)
            playerMovement.enabled = false;
        if (characterController != null)
            characterController.enabled = false;
        yield return StartCoroutine(Fade(1));
        player.position = sitPoint.position;
        player.rotation = sitPoint.rotation;
        isSitting = true;
        yield return StartCoroutine(Fade(0));
        isFading = false;
        if (interactionText != null)
        {
            interactionText.text = "Press E to stand";
            interactionText.gameObject.SetActive(true);
        }
    }
    IEnumerator StandUp()
    {
        isFading = true;
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        yield return StartCoroutine(Fade(1));
        player.position = originalPosition;
        player.rotation = originalRotation;
        isSitting = false;
        playerNearby = false;
        if (characterController != null)
            characterController.enabled = true;
        if (playerMovement != null)
            playerMovement.enabled = true;
        yield return StartCoroutine(Fade(0));
        isFading = false;
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }
    IEnumerator Fade(float targetAlpha)
    {
        if (blackScreen == null)
        {
            Debug.LogError("Assign the Black Screen Image!");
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