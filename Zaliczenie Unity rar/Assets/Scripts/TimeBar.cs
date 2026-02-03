using UnityEngine;
using UnityEngine.UI;

public class TimeBar : MonoBehaviour
{
    public static TimeBar Instance;

    [SerializeField] private Box box;
    [SerializeField] private Image fillTimeArea;
    [SerializeField] private float timeToExplode;
    [SerializeField] private Transform cameraTransform;

    private float timer;

    private void Awake()
    {
        Instance = this;
        timer = timeToExplode;

        cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        CountdownToExplode();
        transform.LookAt(cameraTransform);
    }

    private void CountdownToExplode()
    {
        timer -= Time.deltaTime;

        fillTimeArea.fillAmount = timer / timeToExplode;

        if (timer < 0f)
        {
            if (BoxSelectionSystem.Instance.GetSelectedBox() == box)
            {
                BoxSelectionSystem.Instance.SetSelectedBox(null);
            }
            box.Explosion();
            SoundManager.PlaySound(SoundType.Explosion);
            enabled = false;
        }
    }
}
