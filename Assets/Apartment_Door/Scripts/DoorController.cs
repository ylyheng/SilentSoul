using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DoorController : MonoBehaviour
{
    [Header("Key Settings")]
    public bool keyNeeded = false;
    public bool gotKey;
    public GameObject keyGameObject;
    public string requiredKeyName = "";
    public HoldObjectRightHand playerHand;

    [Header("UI")]
    public GameObject txtToDisplay;

    [Header("Door Sounds")]
    public AudioClip openSound;
    public AudioClip closeSound;

    private bool playerInZone;
    private bool isOpen;
    private bool wasOpened;
    private Animation doorAnim;
    private BoxCollider doorCollider;
    private TMP_Text promptTmp;
    private Text promptLegacy;

    // GameManager uses this
    public bool IsUnlocked => !keyNeeded || wasOpened;

    private string RequiredKey => !string.IsNullOrEmpty(requiredKeyName)
        ? requiredKeyName
        : (keyGameObject != null ? keyGameObject.name : "Key");

    private void Start()
    {
        if (playerHand == null)
            playerHand = FindFirstObjectByType<HoldObjectRightHand>();

        if (txtToDisplay != null)
        {
            promptTmp = txtToDisplay.GetComponentInChildren<TMP_Text>(true);
            promptLegacy = txtToDisplay.GetComponentInChildren<Text>(true);
            txtToDisplay.SetActive(false);
        }

        doorAnim = transform.parent.GetComponent<Animation>();
        doorCollider = transform.parent.GetComponent<BoxCollider>();
    }

    private bool CanOpen()
    {
        if (!keyNeeded) return true;

        return playerHand != null && string.Equals(
            playerHand.CurrentItemName,
            RequiredKey,
            System.StringComparison.OrdinalIgnoreCase);
    }

    private void UpdatePrompt()
    {
        string message;
        if (isOpen) message = "Press 'E' to Close";
        else if (CanOpen()) message = "Press 'E' to Open";
        else message = "Needs " + RequiredKey;

        if (promptTmp != null) promptTmp.text = message;
        else if (promptLegacy != null) promptLegacy.text = message;

        if (doorCollider != null) doorCollider.enabled = !isOpen;
    }

    private void PlayDoorSound(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("No door sound assigned", this);
            return;
        }

        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInZone = true;
        if (txtToDisplay != null) txtToDisplay.SetActive(true);
        UpdatePrompt();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInZone = false;
        if (txtToDisplay != null) txtToDisplay.SetActive(false);
    }

    private void Update()
    {
        if (!playerInZone) return;

        UpdatePrompt();

        if (!Input.GetKeyDown(KeyCode.E) || doorAnim.isPlaying) return;

        if (isOpen)
        {
            doorAnim.Play("Door_Close");
            PlayDoorSound(closeSound);
            isOpen = false;
        }
        else if (CanOpen())
        {
            doorAnim.Play("Door_Open");
            PlayDoorSound(openSound);
            isOpen = true;
            wasOpened = true;
        }
    }
}