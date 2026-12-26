using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
public class TrashPickup : MonoBehaviour
{
    [Header("Player References")]
    public TrashInventory playerInventory;
    public TirednessSystem tirednessSystem;
    [Header("Interaction UI")]
    public TMP_Text interactionText;
    public Slider holdProgressSlider;
    [Header("Pickup Settings")]
    public float pickupHoldTime = 2f;
    private bool playerNearby = false;
    private bool pickedUp = false;
    private float holdTimer = 0f;
    private void Start()
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (holdProgressSlider != null)
        {
            holdProgressSlider.gameObject.SetActive(false);
            holdProgressSlider.minValue = 0f;
            holdProgressSlider.maxValue = 1f;
            holdProgressSlider.value = 0f;
        }
    }
    private void Update()
    {
        if (pickedUp || !playerNearby)
            return;
        if (playerInventory == null)
            return;
        if (playerInventory.HasTrash())
        {
            ShowMessage("You can only carry one piece of trash!");
            ResetProgress();
            return;
        }
        if (tirednessSystem != null &&
            !tirednessSystem.CanPickUpTrash())
        {
            ShowMessage("You're exhausted. You should get some sleep.");
            ResetProgress();
            return;
        }
        ShowMessage("Hold E to pick up trash.");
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
            {
                CompletePickup();
            }
        }
        else
        {
            ResetProgress();
        }
    }
    private void CompletePickup()
    {
        if (pickedUp)
            return;
        if (tirednessSystem != null)
        {
            if (!tirednessSystem.RegisterTrashPickup())
            {
                ResetProgress();
                return;
            }
        }
        pickedUp = true;
        playerInventory.PickUpTrash();
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (holdProgressSlider != null)
            holdProgressSlider.gameObject.SetActive(false);
        gameObject.SetActive(false);
        Debug.Log("Trash successfully collected!");
    }
    private void ShowMessage(string message)
    {
        if (interactionText != null)
        {
            interactionText.text = message;
            interactionText.gameObject.SetActive(true);
        }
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
            playerNearby = true;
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