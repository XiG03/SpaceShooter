using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHP = 3;
    private int currentHP;

    [Header("Death")]
    public GameObject explosionVFX;
    public GameObject weaponItemPrefab;
    [Range(0f, 1f)]
    public float dropChance = 0.2f;

    void Awake()
    {
        currentHP = maxHP;
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;

        if (currentHP <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // Explosion
        if (explosionVFX != null)
        {
            Instantiate(explosionVFX, transform.position, Quaternion.identity);
        }

        // Drop item
        if (weaponItemPrefab != null && Random.value < dropChance)
        {
            Instantiate(weaponItemPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
