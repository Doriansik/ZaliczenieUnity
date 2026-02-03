using System.Collections.Generic;
using UnityEngine;

public class BoxMenu : MonoBehaviour
{


    [SerializeField] private PackageTypeSO boxTypeSO;

    [Header("Movement")]
    [SerializeField] private float moveSpeed;


    [Header("Other")]
    [SerializeField] private List<SpriteRenderer> spriteRenderers;
    [SerializeField] private float positionToDestroy;
    [SerializeField] private float minSpawnForce;
    [SerializeField] private float maxSpawnForce;
    [SerializeField] private float boxLifeTime;


    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        float randomSpawnForce = Random.Range(minSpawnForce, maxSpawnForce);

        rb.AddForce(Vector3.forward * randomSpawnForce, ForceMode.Impulse);

        SetSpriteType();
    }


    private void Update()
    {
        HandleMovement();

        if (transform.position.y < positionToDestroy)
        {
            Die();
        }

    }

    private void HandleMovement()
    {
        Vector3 movement = (Vector3.back * (moveSpeed * Time.deltaTime));
        rb.MovePosition(movement + transform.position);
    }

    private void SetSpriteType()
    {
        for (int i = 0; i < spriteRenderers.Count; i++)
        {
            SpriteRenderer sr = spriteRenderers[i];
            if (sr != null)
            {
                int spriteIndex = i < boxTypeSO.sprites.Length ? i : boxTypeSO.sprites.Length - 1;
                sr.sprite = boxTypeSO.sprites[spriteIndex];
            }
        }
    }


    public void Die()
    {
        Destroy(gameObject, boxLifeTime);
    }

}

