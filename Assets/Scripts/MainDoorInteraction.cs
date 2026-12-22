using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;
public class MainDoorInteraction : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public Behaviour playerMovement;
    public CharacterController characterController;
    [Header("Door Positions")]
    public Transform insidePoint;
    public Transform outsidePoint;
    [Header("Interaction UI")]
    public TMP_Text interactionText;
    [Header("Black Screen")]
    public Image blackScreen;
    public float fadeDuration = 1f;
    private bool playerNearby;
    private bool isOutside;
    private bool isFading;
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
        if (isFading || !playerNearby)
        {
            HideText();
            return;
        }
        if (interactionText != null)
        {
            interactionText.text = isOutside
                ? "Press E to enter house"
                : "Press E to exit house";
            interactionText.gameObject.SetActive(true);
        }
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            StartCoroutine(TransitionDoor());
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (IsPlayer(other))
        {
            playerNearby = true;
        }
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
    IEnumerator TransitionDoor()
    {
        if (insidePoint == null || outsidePoint == null || player == null)
        {
            Debug.LogError("Assign Player, Inside Point and Outside Point!");
            yield break;
        }
        isFading = true;
        HideText();
        if (playerMovement != null)
            playerMovement.enabled = false;
        if (characterController != null)
            characterController.enabled = false;
        yield return StartCoroutine(Fade(1));
        if (isOutside)
        {
            player.position = insidePoint.position;
            player.rotation = insidePoint.rotation;
            isOutside = false;
        }
        else
        {
            player.position = outsidePoint.position;
            player.rotation = outsidePoint.rotation;
            isOutside = true;
        }
        yield return StartCoroutine(Fade(0));
        if (characterController != null)
            characterController.enabled = true;
        if (playerMovement != null)
            playerMovement.enabled = true;
        isFading = false;
        playerNearby = false;
        HideText();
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