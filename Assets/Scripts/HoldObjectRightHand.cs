using System;
using UnityEngine;

/// <summary>
/// Shows the item you just picked up in your right hand.
/// Attach to an empty object that is a CHILD of the Main Camera
/// (so it moves with the view). The held object spawns at this
/// transform's position and rotation.
/// </summary>
public class HoldObjectRightHand : MonoBehaviour
{
    
    [Serializable]
    public class HeldItem
    {
        [Tooltip("Must match the Item Name on PickupItem, e.g. Orb, Stone, Cube.")]
        public string itemName;
        public GameObject prefab;
        [Tooltip("Fine-tune placement relative to this hand object.")]
        public Vector3 positionOffset;
        public Vector3 rotationOffset;
        public Vector3 scale = Vector3.one;
    }

    public string CurrentItemName => currentItemName;
    public GameObject CurrentObject => currentObject;

    [Header("References")]
    [SerializeField] private Inventory inventory;   // drag the Player here (auto-finds if empty)
    [SerializeField] AutoReplayAudio soundManager;
    [SerializeField] EnemySpawner enemySpawner;

    [Header("Items you can hold")]
    [SerializeField] private HeldItem[] heldItems;

    private GameObject currentObject;
    private string currentItemName;
    private GameManager gameManager;
    private bool isChasing;
    private bool chaseStateInitialized;

    void Awake()
    {
        if (inventory == null) inventory = FindFirstObjectByType<Inventory>();
    }

    void OnEnable()
    {
        if (inventory == null) return;
        inventory.OnSelectedItemChanged += HandleSelectedItemChanged;
        inventory.OnChanged += HandleInventoryChanged;
        inventory.OnItemAdded += HandleItemAdded;
        gameManager = GameManager.Instance;
        if (gameManager != null)
            gameManager.OnPocketInserted += HandlePocketInserted;

        HandleSelectedItemChanged(inventory.SelectedItemName);
        RefreshChaseState();
    }

    void OnDisable()
    {
        if (inventory != null)
        {
            inventory.OnSelectedItemChanged -= HandleSelectedItemChanged;
            inventory.OnChanged -= HandleInventoryChanged;
            inventory.OnItemAdded -= HandleItemAdded;
        }

        if (gameManager != null)
            gameManager.OnPocketInserted -= HandlePocketInserted;
    }

    void Update()
    {
        if (inventory != null && Input.GetKeyDown(KeyCode.R))
            inventory.CycleSelectedItem();
    }

    private void HandleSelectedItemChanged(string itemName)
    {
        if (string.IsNullOrEmpty(itemName))
        {
            Release();
            return;
        }

        Hold(itemName);
    }

    private void HandleInventoryChanged()
    {
        RefreshChaseState();
    }

    private void HandlePocketInserted(GameManager.PocketLevel level)
    {
        RefreshChaseState();
    }

    private void HandleItemAdded(string itemName, int amount)
    {
        if (itemName != "Orb" && itemName != "Cube" && itemName != "Stone") return;
        HeldItem entry = FindEntry(itemName);
        if (entry == null || entry.prefab == null) return;
        if (gameManager == null || gameManager.insertedPockets < 1 || enemySpawner == null) return;

        enemySpawner.SpawnForLevel(gameManager.insertedPockets >= 2 ? 3 : 2);
        if (isChasing) DollChaser.SetAllChasing(true);
    }

    private void RefreshChaseState()
    {
        bool shouldChase = false;
        if (inventory != null && gameManager != null && gameManager.insertedPockets >= 1)
        {
            foreach (var item in inventory.Items)
            {
                if (item.Value > 0 && item.Key != "GoldenKey")
                {
                    shouldChase = true;
                    break;
                }
            }
        }

        if (chaseStateInitialized && shouldChase == isChasing) return;

        bool wasInitialized = chaseStateInitialized;
        isChasing = shouldChase;
        chaseStateInitialized = true;
        DollChaser.SetAllChasing(isChasing);
        if (soundManager && (isChasing || wasInitialized))
            soundManager.Play(isChasing ? "chassing" : "default");
    }

    public void Hold(string itemName)
    {
        HeldItem entry = FindEntry(itemName);
        if (entry == null || entry.prefab == null)
        {
            Release();
            return;
        }

        Release();

        currentObject = Instantiate(entry.prefab, transform);
        currentObject.transform.localScale = entry.scale;
        currentObject.transform.localPosition = entry.positionOffset;
        currentObject.transform.localRotation = Quaternion.Euler(entry.rotationOffset);
        currentItemName = itemName;

        MakeDecorative(currentObject);
    }

    public void Release()
    {
        if (currentObject != null) Destroy(currentObject);
        currentObject = null;
        currentItemName = null;
    }

    private HeldItem FindEntry(string itemName)
    {
        if (heldItems == null) return null;
        foreach (HeldItem h in heldItems)
            if (h != null && h.itemName == itemName) return h;
        return null;
    }

    // The held copy is only visual: no collision, physics, pickup or tag
    private static void MakeDecorative(GameObject obj)
    {
        foreach (Interactable i in obj.GetComponentsInChildren<Interactable>(true)) Destroy(i);
        foreach (Orb o in obj.GetComponentsInChildren<Orb>(true)) Destroy(o);
        foreach (Collider c in obj.GetComponentsInChildren<Collider>(true)) Destroy(c);
        foreach (Rigidbody rb in obj.GetComponentsInChildren<Rigidbody>(true)) Destroy(rb);
        foreach (Transform t in obj.GetComponentsInChildren<Transform>(true))
            t.gameObject.tag = "Untagged";
    }
}