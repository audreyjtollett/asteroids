using UnityEngine;

public class AsteroidHealth : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;

    public Sprite[] healthSprites; 
    // Element 0 = 3 HP sprite
    // Element 1 = 2 HP sprite
    // Element 2 = 1 HP sprite

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;
        UpdateSprite();
    }

    public void TakeDamage(int dmg)
    {
        currentHealth -= dmg;

        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
        else
        {
            UpdateSprite();
        }
    }

    void UpdateSprite()
    {
        int index = Mathf.Clamp(maxHealth - currentHealth, 0, healthSprites.Length - 1);
        sr.sprite = healthSprites[index];
    }
    void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Bullet"))
            {
                Debug.Log("Bullet hit nuclear asteroid!");
                TakeDamage(1); // Damage the asteroid appropriately
                Destroy(other.gameObject); // Destroy the bullet
            }
        }
}
