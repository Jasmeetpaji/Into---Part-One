using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
public class TrashPickup : MonoBehaviour
{
    [Header("Player")]
    public TrashInventory playerInventory;
    [Header("UI")]
    public TMP_Text interactionText;
    public Slider holdProgressSlider;
    [Header("Pickup Settings")]
    public float pickupHoldTime = 2f;
    private bool playerNearby = false;
    private float holdTimer = 0f;
    private bool pickedUp = false;
    private void Start()
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (holdProgressSlider != null)
        {
            holdProgressSlider.gameObject.SetActive(false);
            holdProgressSlider.value = 0f;
            holdProgressSlider.maxValue = 1f;
        }
    }
    private void Update()
    {
        if (!playerNearby || pickedUp)
            return;
        if (playerInventory == null)
            return;
        if (playerInventory.HasTrash())
        {
            if (interactionText != null)
            {
                interactionText.gameObject.SetActive(true);
                interactionText.text = "You can only carry one piece of trash!";
            }
            ResetProgress();
            return;
        }
        if (interactionText != null)
        {
            interactionText.gameObject.SetActive(true);
            interactionText.text = "Hold E to pick up trash";
        }
        if (Keyboard.current == null)
            return;
        if (Keyboard.current.eKey.isPressed)
        {
            holdTimer += Time.deltaTime;
            if (holdProgressSlider != null)
            {
                holdProgressSlider.gameObject.SetActive(true);
                holdProgressSlider.value =
                    Mathf.Clamp01(holdTimer / pickupHoldTime);
            }
            if (holdTimer >= pickupHoldTime)
                CompletePickup();
        }
        else
        {
            ResetProgress();
        }
    }
    private void CompletePickup()
    {
        if (pickedUp || playerInventory == null)
            return;
        pickedUp = true;
        playerInventory.PickUpTrash();
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (holdProgressSlider != null)
            holdProgressSlider.gameObject.SetActive(false);
        gameObject.SetActive(false);
        Debug.Log("You picked up the trash!");
    }
    private void ResetProgress()
    {
        holdTimer = 0f;
        if (holdProgressSlider != null)
        {
            holdProgressSlider.value = 0f;
            holdProgressSlider.gameObject.SetActive(false);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            ResetProgress();
            if (interactionText != null)
                interactionText.gameObject.SetActive(false);
        }
    }
}