    using UnityEngine;

    public class Bullet : MonoBehaviour
    {
        public float speed = 10f;
        //public float lifetime = 2f; // How long the bullet exists
        public Vector2 direction;
        private Rigidbody2D rb;
        [SerializeField]
        public GameObject fragileSplitPrefab;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            // Set the bullet's initial velocity in its forward direction
            rb.linearVelocity = direction * speed; 
            // Destroy(gameObject, lifetime); // Destroy the bullet after a set time
        }

        // void OnTriggerEnter2D(Collider2D other)
        // {
        //     Debug.Log("Bullet hit something");
        //     // Example: If the bullet hits an enemy, destroy both
        //     if (other.CompareTag("Asteroid")) 
        //     {
        //         Debug.Log("Bullet hit asteroid!");
        //         Destroy(other.gameObject); // Destroy the enemy
        //         Destroy(gameObject); // Destroy the bullet
        //     }
        //     if (other.CompareTag("Fragile Asteroid")) 
        //     {
        //         Debug.Log("Bullet hit fragile asteroid!");
        //         Instantiate(fragileSplitPrefab, other.gameObject.transform.position, Quaternion.identity);
        //         Destroy(other.gameObject); // Destroy the enemy
        //         Destroy(gameObject); // Destroy the bullet
        //     }
        // }
        void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Nuclear Asteroid"))
            {
                Debug.Log("Bullet hit nuclear asteroid!");
                //collision.gameObject.TakeDamage();
                Destroy(gameObject); // Destroy the bullet
            }
        }
        void OnParticleCollision(GameObject other)
        {
            Debug.Log("Bullet hit particle");
            if (other.CompareTag("Asteroid")) 
            {
                Debug.Log("Bullet hit asteroid!");
                //Destroy(other.gameObject); // Destroy the enemy
                Destroy(gameObject); // Destroy the bullet
            }
            if (other.CompareTag("Fragile Asteroid")) 
            {
                Debug.Log("Bullet hit fragile asteroid!");
                Instantiate(fragileSplitPrefab, gameObject.transform.position, Quaternion.identity);
                //Destroy(other.gameObject); // Destroy the enemy
                Destroy(gameObject); // Destroy the bullet
            }
        }
    }