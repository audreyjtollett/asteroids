using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;


public class Player_Controller : MonoBehaviour

{
    Rigidbody2D rb;
    public GameObject bulletPrefab;
    public float fireRate = 0.5f;
    private float nextFireTime;
    public Vector2 movement;
    private Vector2 startPosition;
    [SerializeField]
    private float speed;
    public GameObject youDied;
    public GameObject followObj;
    private Vector2 mousePos;
    private Transform target; //Assign to the object you want to rotate
    private Vector2 object_pos;
    private float angle;
    public Vector2 direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = 10;
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
        youDied.SetActive(false);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movement * speed;
    }

    // void Update()
    // {
    //     object_pos = Camera.main.WorldToScreenPoint(rb.position);
    //     mousePos.x = mousePos.x - object_pos.x;
    //     mousePos.y = mousePos.y - object_pos.y;
    //     angle = Mathf.Atan2(mousePos.y, mousePos.x) * Mathf.Rad2Deg;
    //     transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    // }
    void Update()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        direction = (mouseWorldPos - transform.position).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle-90));
    }

    void OnMove(InputValue value)
    {
        //Debug.Log("Move action triggered: " + value.Get<Vector2>());
        movement = value.Get<Vector2>();
    }

    void OnMouseMovement(InputValue value)
    {
        Vector2 mousePos = value.Get<Vector2>();
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        followObj.transform.position = worldPos /* mouse position */;
        //Debug.Log("Mouse position: " + mousePos);
    }

    void OnAttack()
    {
        Debug.Log("pew pew");
        Shoot();
        nextFireTime = Time.time + fireRate;
    }
    void Shoot()
    {
        // Instantiate the bullet slightly in front of the player
        GameObject bulletInstance = Instantiate(
            bulletPrefab, 
            rb.position + direction, 
            Quaternion.identity
        );

        // Pass the direction from the player to the bullet
        Bullet bulletScript = bulletInstance.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.direction = direction;
        }
    }

    void OnParticleCollision(GameObject other)
    {
        if (other.CompareTag("Asteroid")||other.CompareTag("Fragile Asteroid")||other.CompareTag("Nuclear Asteroid"))
        {
            Debug.Log("Hit by an asteroid!");
            StartCoroutine(Death());
        }
    }
    
    IEnumerator Death()
    {
        Debug.Log("Death sequence triggered!");
        speed = 0;
        youDied.SetActive(true);
        yield return new WaitForSeconds(2);
        Respawn();
    }

    void Respawn()
    {
        speed = 10;
        Debug.Log("Respawn sequence triggered!");
        transform.position = startPosition;
        rb.linearVelocity = Vector2.zero;
        movement = new Vector2(0f, 0f);
        youDied.SetActive(false);
    }
}
