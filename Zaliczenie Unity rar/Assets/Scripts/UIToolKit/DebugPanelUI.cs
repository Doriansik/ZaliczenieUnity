using UnityEngine;
using UnityEngine.UIElements;
using System;

public class DebugPanelUI : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;

    private Label selectedBoxLabel;

    private void Awake()
    {
        selectedBoxLabel = uiDocument.rootVisualElement.Q<Label>("SelectedBoxLabel");

        BoxSelectionSystem.Instance.OnSelectedBoxChanged += OnSelectedBoxChanged;
    }

    private void OnDestroy()
    {
        BoxSelectionSystem.Instance.OnSelectedBoxChanged -= OnSelectedBoxChanged;
    }

    private void OnSelectedBoxChanged(object sender, EventArgs e)
    {
        Box box = BoxSelectionSystem.Instance.GetSelectedBox();
        selectedBoxLabel.text = box != null
            ? $"Selected Box: {box.GetBoxTypeSO().name}"
            : "Selected Box: None";
    }
}
