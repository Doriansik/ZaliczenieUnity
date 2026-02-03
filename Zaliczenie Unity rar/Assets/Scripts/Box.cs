using System.Collections.Generic;
using UnityEngine;

public class Box : SelectableObject, ISelectable
{
    public static List<Box> boxList = new List<Box>();

    [SerializeField] private PackageTypeSO boxTypeSO;

    [Header("Movement")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float controllableMoveSpeed;
    [SerializeField] private float selectedBoxMovementSpeedMultiplier;
    [SerializeField] private float scrollMultiplier;

    [Header("Explosion")]
    [SerializeField] private float explosionForce;
    [SerializeField] private float explosionRadius;
    [SerializeField] private Transform particlePosition;
    [SerializeField] private ParticleSystem explosionVFX;
    [SerializeField] private ParticleSystem healVFX;

    [Header("Other")]
    [SerializeField] private List<SpriteRenderer> spriteRenderers;
    [SerializeField] private float positionToDestroy;
    [SerializeField] private float minSpawnForce;
    [SerializeField] private float maxSpawnForce;
    [SerializeField] private float boxLifeTime;

    private Rigidbody rb;
    private float moveY;
    private float moveZ;
    private float startingBoxMovementSpeed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        float randomSpawnForce = Random.Range(minSpawnForce, maxSpawnForce);
        rb.AddForce(Vector3.right * randomSpawnForce, ForceMode.Impulse);

        boxList.Add(this);
        startingBoxMovementSpeed = moveSpeed;

        SetSpriteType();
    }

    private void Update()
    {
        HandleInput();
        HandleMovement();

        if (transform.position.y < positionToDestroy)
        {
            Die();
        }
    }

    private void HandleInput()
    {
        moveZ = Input.GetAxisRaw("Vertical");
        moveY = Input.GetAxis("Mouse ScrollWheel");
    }

    private void HandleMovement()
    {
        Vector3 movement = Vector3.right * (moveSpeed * Time.deltaTime);
        rb.MovePosition(movement + transform.position);
    }

    public override void HandleControllingMovement()
    {
        float minY = 0f;
        float maxY = 5f;

        float newY = Mathf.Clamp(
            transform.position.y + moveY * controllableMoveSpeed * scrollMultiplier * Time.deltaTime,
            minY,
            maxY
        );

        Vector3 controllableMovement = new Vector3(
            0,
            newY - transform.position.y,
            moveZ * controllableMoveSpeed * Time.deltaTime
        );

        rb.AddForce(controllableMovement, ForceMode.VelocityChange);
    }

    public void OnSelected()
    {
        moveSpeed *= selectedBoxMovementSpeedMultiplier;
    }

    public void OnDeselected()
    {
        moveSpeed = startingBoxMovementSpeed;
    }

    public void Explosion()
    {
        rb.AddExplosionForce(explosionForce, particlePosition.position, explosionRadius);
        Instantiate(explosionVFX, particlePosition.position, Quaternion.identity);
        Die();
    }

    public void SpawnHealParticle()
    {
        Instantiate(healVFX, particlePosition.position, Quaternion.identity);
    }

    public void Die()
    {
        Destroy(gameObject, boxLifeTime);
    }

    private void OnDestroy()
    {
        boxList.Remove(this);
    }

    public PackageTypeSO GetBoxTypeSO()
    {
        return boxTypeSO;
    }

    public float SetMoveSpeed(float boxSpeed)
    {
        moveSpeed = boxSpeed;
        return moveSpeed;
    }

    private void SetSpriteType()
    {
        for (int i = 0; i < spriteRenderers.Count; i++)
        {
            SpriteRenderer sr = spriteRenderers[i];
            if (sr == null) continue;

            int spriteIndex = i < boxTypeSO.sprites.Length
                ? i
                : boxTypeSO.sprites.Length - 1;

            sr.sprite = boxTypeSO.sprites[spriteIndex];
        }
    }
}
