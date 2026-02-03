using UnityEngine;

public class ContainerManager : MonoBehaviour
{
    [SerializeField] private PackageTypeSO containerTypeSO;
    [SerializeField] private Inventory inventory;
    [SerializeField] private float boxLifeTime;

    [SerializeField] private float boxStartSpeed;
    [SerializeField] private float boxPenaltySpeed;

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.TryGetComponent(out Box box)) return;

        Collider boxCollider = box.GetComponent<Collider>();
        TimeBar timeBar = box.GetComponentInChildren<TimeBar>();

        if (boxCollider != null) boxCollider.enabled = false;
        if (timeBar != null) timeBar.enabled = false;

        if (containerTypeSO == null || inventory == null || box.GetBoxTypeSO() == null)
        {
            return;
        }

        bool isCorrectType = box.GetBoxTypeSO().packageType == containerTypeSO.packageType;

        if (isCorrectType)
        {
            box.SpawnHealParticle();

            foreach (Box boxlist in Box.boxList)
            {
                if (boxlist != null)
                {
                    boxlist.SetMoveSpeed(boxStartSpeed);
                }
            }

            inventory.AddItem(box.GetBoxTypeSO());
            box.Die();

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScore();
            }

            SoundManager.PlaySound(SoundType.Heal);
        }
        else
        {
            if (BoxSelectionSystem.Instance != null &&
                BoxSelectionSystem.Instance.GetSelectedBox() == box)
            {
                BoxSelectionSystem.Instance.Deselect();
            }

            foreach (Box boxlist in Box.boxList)
            {
                if (boxlist != null)
                {
                    boxlist.SetMoveSpeed(boxPenaltySpeed);
                }
            }

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.DockScore();
            }

            box.Explosion();
            SoundManager.PlaySound(SoundType.Explosion);
        }
    }

    public PackageTypeSO GetContainerTypeSO()
    {
        return containerTypeSO;
    }
}
