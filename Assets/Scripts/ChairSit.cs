using UnityEngine;
using TMPro;
public class ChairSit : MonoBehaviour
{
    [Header("References")]
    public GameObject player;
    public Transform sitPoint;
    public Transform standPoint;
    public TextMeshProUGUI interactionText;
    private bool playerNearby;
    private bool isSitting;
    private CharacterController controller;
    private PlayerController movement;
    void Start()
    {
        controller = player.GetComponent<CharacterController>();
        movement = player.GetComponent<PlayerController>();
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (playerNearby && !isSitting)
                SitDown();
            else if (isSitting)
                StandUp();
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<CharacterController>() == controller)
        {
            playerNearby = true;
            ShowText("PRESS E TO SIT");
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<CharacterController>() == controller && !isSitting)
        {
            playerNearby = false;
            HideText();
        }
    }
    void SitDown()
    {
        if (sitPoint == null) return;
        controller.enabled = false;
        player.transform.SetPositionAndRotation(
            sitPoint.position,
            sitPoint.rotation
        );
        controller.enabled = true;
        movement.enabled = false;
        isSitting = true;
        ShowText("PRESS E TO STAND");
    }
    void StandUp()
    {
        controller.enabled = false;
        player.transform.SetPositionAndRotation(
            standPoint.position,
            standPoint.rotation
        );
        controller.enabled = true;
        movement.enabled = true;
        isSitting = false;
        playerNearby = false;
        HideText();
    }
    void ShowText(string message)
    {
        if (interactionText == null) return;
        interactionText.text = message;
        interactionText.gameObject.SetActive(true);
    }
    void HideText()
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }
}