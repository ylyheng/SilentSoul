using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Simple inventory: item name -> count. Attach to the Player.
/// Other scripts (and later a UI) listen to OnChanged to refresh.
/// </summary>
public class Inventory : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("0 = unlimited. Otherwise the max number of different item types.")]
    [SerializeField] private int maxSlots = 3;

    [Header("Debug")]
    [SerializeField] private bool logChanges = true;

    public readonly Dictionary<string, int> items = new Dictionary<string, int>();
    private readonly List<string> itemOrder = new List<string>();
    private string selectedItemName;

    /// <summary>Fired when inventory contents or the selected item changes.</summary>
    public event Action OnChanged;

    /// <summary>Fired when the selected inventory item changes.</summary>
    public event Action<string> OnSelectedItemChanged;

    /// <summary>Fired after an item is added (name, amount added).</summary>
    public event Action<string, int> OnItemAdded;

    /// <summary>Fired after an item is removed (name, amount removed).</summary>
    public event Action<string, int> OnItemRemoved;

    public IReadOnlyDictionary<string, int> Items => items;
    public IReadOnlyList<string> ItemOrder => itemOrder;
    public string SelectedItemName => selectedItemName;

    public bool Add(string itemName, int amount = 1)
    {
        if (string.IsNullOrEmpty(itemName) || amount <= 0) return false;

        bool isNew = !items.ContainsKey(itemName);
        if (isNew && maxSlots > 0 && items.Count >= maxSlots)
        {
            if (logChanges) Debug.Log("[Inventory] Full, can't pick up " + itemName);
            return false;
        }

        if (isNew) itemOrder.Add(itemName);
        items[itemName] = GetCount(itemName) + amount;
        SetSelectedItem(itemName);
        Changed();
        OnItemAdded?.Invoke(itemName, amount);
        return true;
    }

    public bool Remove(string itemName, int amount = 1)
    {
        if (!Has(itemName, amount)) return false;

        items[itemName] -= amount;
        if (items[itemName] <= 0)
        {
            items.Remove(itemName);
            int removedIndex = itemOrder.IndexOf(itemName);
            if (removedIndex >= 0) itemOrder.RemoveAt(removedIndex);

            if (selectedItemName == itemName)
            {
                string nextSelection = itemOrder.Count == 0
                    ? null
                    : itemOrder[Mathf.Clamp(removedIndex, 0, itemOrder.Count - 1)];
                SetSelectedItem(nextSelection);
            }
        }

        Changed();
        OnItemRemoved?.Invoke(itemName, amount);
        return true;
    }

    public void CycleSelectedItem()
    {
        if (itemOrder.Count < 2) return;

        int currentIndex = itemOrder.IndexOf(selectedItemName);
        int nextIndex = (currentIndex + 1 + itemOrder.Count) % itemOrder.Count;
        if (SetSelectedItem(itemOrder[nextIndex]))
            OnChanged?.Invoke();
    }

    private bool SetSelectedItem(string itemName)
    {
        if (selectedItemName == itemName) return false;

        selectedItemName = itemName;
        OnSelectedItemChanged?.Invoke(selectedItemName);
        return true;
    }

    public bool Has(string itemName, int amount = 1)
    {
        return GetCount(itemName) >= amount;
    }


    public int GetCount(string itemName)
    {
        return items.TryGetValue(itemName, out int count) ? count : 0;
    }

    private void Changed()
    {
        if (logChanges) Debug.Log("[Inventory] " + Summary());
        OnChanged?.Invoke();
    }

    private string Summary()
    {
        if (items.Count == 0) return "(empty)";
        var parts = new List<string>();
        foreach (var kv in items) parts.Add(kv.Key + " x" + kv.Value);
        return string.Join(", ", parts);
    }
}