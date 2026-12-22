using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;
public class BathroomInteraction : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public Behaviour playerMovement;
    public CharacterController characterController;
    [Header("Bathroom Positions")]
    public Transform outsidePoint;
    public Transform insidePoint;
    [Header("Interaction UI")]
    public TMP_Text interactionText;
    [Header("Black Screen")]
    public Image blackScreen;
    public float fadeDuration = 1f;
    private bool playerNearby;
    private bool isInside;
    private bool isFading;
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
        if (!playerNearby)
        {
            if (interactionText != null)
                interactionText.gameObject.SetActive(false);

            return;
        }
        if (interactionText != null)
        {
            interactionText.gameObject.SetActive(true);
            interactionText.text = isInside
                ? "Press E to exit bathroom"
                : "Press E to enter bathroom";
        }
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            StartCoroutine(TransitionBathroom());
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
            if (interactionText != null)
                interactionText.gameObject.SetActive(false);
        }
    }
    IEnumerator TransitionBathroom()
    {
        if (insidePoint == null || outsidePoint == null)
        {
            Debug.LogError("Assign Inside Point and Outside Point!");
            yield break;
        }
        isFading = true;
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (playerMovement != null)
            playerMovement.enabled = false;
        if (characterController != null)
            characterController.enabled = false;
        yield return StartCoroutine(Fade(1));
        if (isInside)
        {
            player.position = outsidePoint.position;
            player.rotation = outsidePoint.rotation;
            isInside = false;
        }
        else
        {
            player.position = insidePoint.position;
            player.rotation = insidePoint.rotation;
            isInside = true;
        }
        yield return StartCoroutine(Fade(0));
        if (characterController != null)
            characterController.enabled = true;
        if (playerMovement != null)
            playerMovement.enabled = true;
        isFading = false;
        if (interactionText != null)
        {
            interactionText.text = isInside
                ? "Press E to exit bathroom"
                : "Press E to enter bathroom";
            interactionText.gameObject.SetActive(true);
        }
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