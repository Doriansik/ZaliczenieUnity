using UnityEngine;

public class SelectedBoxVisual : MonoBehaviour
{
    [SerializeField] private Box box;
    [SerializeField] private int outlineLayer;
    [SerializeField] private int boxLayer;
    [SerializeField] private GameObject outlineGameObject;

    private void Start()
    {
        BoxSelectionSystem.Instance.OnSelectedBoxChanged += BoxSelectionSystem_OnSelectedBoxChanged;
    }

    private void BoxSelectionSystem_OnSelectedBoxChanged(object sender, System.EventArgs e)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (box != null) 
        {
            if (BoxSelectionSystem.Instance.GetSelectedBox() == box)
            {
                outlineGameObject.layer = outlineLayer;
            }
            else
            {
                outlineGameObject.layer = boxLayer;
            }
        }
            return;
    }
}
