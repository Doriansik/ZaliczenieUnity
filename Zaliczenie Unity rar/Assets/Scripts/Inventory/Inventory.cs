using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public event Action OnInventoryChanged;

    private List<PackageTypeSO> items = new List<PackageTypeSO>();

    public void AddItem(PackageTypeSO item)
    {
        items.Add(item);
        OnInventoryChanged?.Invoke();
    }

    public IReadOnlyList<PackageTypeSO> GetItems()
    {
        return items;
    }
}
