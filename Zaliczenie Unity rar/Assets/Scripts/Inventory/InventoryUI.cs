using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemName;

    private void Awake()
    {
        inventory.OnInventoryChanged += RefreshUI;
    }

    private void OnDestroy()
    {
        inventory.OnInventoryChanged -= RefreshUI;
    }

    private void RefreshUI()
    {
        var items = inventory.GetItems();

        if (items.Count == 0)
        {
            itemIcon.enabled = false;
            itemName.text = "Inventory empty";
            return;
        }

        PackageTypeSO lastItem = items[^1];

        itemIcon.enabled = true;
        itemIcon.sprite = lastItem.sprites[0];
        itemName.text = lastItem.name;
    }
}
