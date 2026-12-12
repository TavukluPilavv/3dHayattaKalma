using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InventoryStack
{
    public string itemId;
    public int amount;
    public InventoryStack(string id, int count) { itemId = id; amount = count; }
}

public class SurvivalInventory : MonoBehaviour
{
    public const int SlotCount = 15;
    [SerializeField] List<InventoryStack> slots = new List<InventoryStack>(SlotCount);
    public IReadOnlyList<InventoryStack> Slots => slots;
    public event Action OnInventoryChanged;

    void Awake()
    {
        while (slots.Count < SlotCount) slots.Add(null);
        if (slots.Count > SlotCount) slots.RemoveRange(SlotCount, slots.Count - SlotCount);
    }

    public bool Add(string itemId, int amount = 1)
    {
        if (string.IsNullOrWhiteSpace(itemId) || amount <= 0) return false;
        for (int i = 0; i < SlotCount; i++)
        {
            if (slots[i] != null && slots[i].itemId == itemId)
            {
                slots[i].amount += amount;
                OnInventoryChanged?.Invoke();
                return true;
            }
        }
        for (int i = 0; i < SlotCount; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = new InventoryStack(itemId, amount);
                OnInventoryChanged?.Invoke();
                return true;
            }
        }
        return false;
    }

    public bool Has(string itemId, int amount)
    {
        int total = 0;
        foreach (var slot in slots)
            if (slot != null && slot.itemId == itemId) total += slot.amount;
        return total >= amount;
    }

    public bool Remove(string itemId, int amount)
    {
        if (!Has(itemId, amount)) return false;
        for (int i = 0; i < SlotCount && amount > 0; i++)
        {
            var slot = slots[i];
            if (slot == null || slot.itemId != itemId) continue;
            int take = Mathf.Min(slot.amount, amount);
            slot.amount -= take;
            amount -= take;
            if (slot.amount <= 0) slots[i] = null;
        }
        OnInventoryChanged?.Invoke();
        return true;
    }
}
