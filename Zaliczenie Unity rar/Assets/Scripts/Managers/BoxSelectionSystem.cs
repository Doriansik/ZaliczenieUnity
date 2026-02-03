using System;
using UnityEngine;

public class BoxSelectionSystem : MonoBehaviour
{
    public static BoxSelectionSystem Instance { get; private set; }

    public event EventHandler OnSelectedBoxChanged;

    [SerializeField] private LayerMask boxLayerMask;

    private Box selectedBox;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TryHandleBoxSelection();
        }

        if (selectedBox != null)
        {
            selectedBox.HandleControllingMovement();
        }
    }

    private void TryHandleBoxSelection()
    {
        if (Camera.main == null) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, float.MaxValue, boxLayerMask))
        {
            Box box = hit.transform.GetComponentInParent<Box>();
            if (box != null)
            {
                SetSelectedBox(box);
            }
        }
    }

    public void SetSelectedBox(Box newBox)
    {
        if (selectedBox != null &&
            selectedBox.TryGetComponent<ISelectable>(out var oldSelectable))
        {
            oldSelectable.OnDeselected();
        }

        selectedBox = newBox;

        if (selectedBox == null)
        {
            OnSelectedBoxChanged?.Invoke(this, EventArgs.Empty);
            return;
        }

        if (selectedBox.TryGetComponent<ISelectable>(out var newSelectable))
        {
            newSelectable.OnSelected();
        }

        OnSelectedBoxChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Deselect()
    {
        SetSelectedBox(null);
    }

    public Box GetSelectedBox() => selectedBox;
}
