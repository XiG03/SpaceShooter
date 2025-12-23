using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 1.5f;

    private float fireTimer;
    private Rigidbody2D rb;

    [Header("Drop")]
    public GameObject weaponItemPrefab;
    [Range(0f, 1f)]
    public float dropChance = 0.2f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        rb.linearVelocity = Vector2.down * moveSpeed;
    }

    void Update()
    {
        Shoot();
    }

    void Shoot()
    {
        fireTimer += Time.deltaTime;

        if (fireTimer >= fireRate)
        {
            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            fireTimer = 0f;
        }
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (Random.value < dropChance)
        {
            Instantiate(weaponItemPrefab, transform.position, Quaternion.identity);
        }
    }
}
