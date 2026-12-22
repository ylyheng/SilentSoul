using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DoorController : MonoBehaviour
{
    [Header("Key Settings")]
    public bool keyNeeded = false;
    public bool gotKey;
    [SerializeField] private bool isUnlocked;
    public GameObject keyGameObject;           // Assign the key object/prefab (its name is used if requiredKeyName is empty)
    public string requiredKeyName = "";        // Must match HeldItem.itemName in HoldObjectRightHand
    public HoldObjectRightHand playerHand;     // Auto-finds in scene if left empty

    public bool IsUnlocked => isUnlocked;

    [Header("UI")]
    public GameObject txtToDisplay;

    private bool playerInZone;
    private Animation doorAnim;
    private BoxCollider doorCollider;

    private TMP_Text promptTmp;
    private Text promptLegacy;

    private enum DoorState
    {
        Closed,
        Opened,
        Jammed
    }

    private DoorState doorState = DoorState.Closed;

    private string RequiredKey => !string.IsNullOrEmpty(requiredKeyName)
        ? requiredKeyName
        : (keyGameObject != null ? keyGameObject.name : "Key");

    private void Start()
    {
        playerInZone = false;
        doorState = DoorState.Closed;
        if (!keyNeeded) isUnlocked = true;

        if (playerHand == null)
            playerHand = FindFirstObjectByType<HoldObjectRightHand>();

        if (txtToDisplay != null)
        {
            promptTmp = txtToDisplay.GetComponentInChildren<TMP_Text>(true);
            promptLegacy = txtToDisplay.GetComponentInChildren<Text>(true);
            txtToDisplay.SetActive(false);

            if (promptTmp == null && promptLegacy == null)
                Debug.LogError("DoorController: 'Txt To Display' has no TextMeshPro or Text component", this);
        }
        else
        {
            Debug.LogError("DoorController: assign 'Txt To Display'", this);
        }

        doorAnim = transform.parent.GetComponent<Animation>();
        doorCollider = transform.parent.GetComponent<BoxCollider>();

        if (keyNeeded && string.IsNullOrEmpty(requiredKeyName) && keyGameObject == null)
        {
            Debug.LogError("DoorController: Assign Key GameObject or Required Key Name", this);
        }
    }

    private void SetPrompt(string message)
    {
        if (promptTmp != null) promptTmp.text = message;
        else if (promptLegacy != null) promptLegacy.text = message;
    }

    private void ShowPrompt(bool show)
    {
        if (txtToDisplay != null) txtToDisplay.SetActive(show);
    }

    private bool IsHoldingRightKey()
    {
        if (playerHand == null || string.IsNullOrEmpty(playerHand.CurrentItemName))
            return false;

        return string.Equals(playerHand.CurrentItemName, RequiredKey, System.StringComparison.OrdinalIgnoreCase);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return; // Remove this line if your Player isn't tagged "Player"
        playerInZone = true;
        ShowPrompt(true);
        UpdatePrompt();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInZone = false;
        ShowPrompt(false);
    }

    private void UpdatePrompt()
    {
        if (doorState == DoorState.Opened)
        {
            SetPrompt("Press 'E' to Close");
            doorCollider.enabled = false;
            return;
        }

        doorCollider.enabled = true;

        if (!keyNeeded || isUnlocked)
        {
            SetPrompt("Press 'E' to Open");
        }
        else if (IsHoldingRightKey())
        {
            SetPrompt($"Press 'E' to Open ({RequiredKey})");
        }
        else if (doorState == DoorState.Jammed)
        {
            SetPrompt($"Wrong key! Needs {RequiredKey}");
        }
        else
        {
            SetPrompt($"Needs {RequiredKey} (Press 'E' to Try)");
        }
    }

    private void Update()
    {
        if (!playerInZone) return;

        UpdatePrompt();

        if (Input.GetKeyDown(KeyCode.E) && !doorAnim.isPlaying)
        {
            if (doorState == DoorState.Opened)
            {
                doorAnim.Play("Door_Close");
                doorState = DoorState.Closed;
            }
            else if (!keyNeeded || isUnlocked || IsHoldingRightKey())
            {
                if (keyNeeded) isUnlocked = true;
                doorAnim.Play("Door_Open");
                doorState = DoorState.Opened;
            }
            else
            {
                if (doorAnim.GetClip("Door_Jam") != null)
                    doorAnim.Play("Door_Jam");
                doorState = DoorState.Jammed;
            }
        }
    }
}