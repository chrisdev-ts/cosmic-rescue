using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 10f;
    public float rotationSpeed = 15f;
    public float minDistance = -10f;

    [Header("Disparo")]
    public GameObject posProjectile;
    public GameObject projectile;
    public float fireRate = 0.5f;
    private float nextFireTime = 0f;

    private Rigidbody rb;
    private bool isDead = false;
    private Transform cameraTransform;
    
    private Vector3 movementDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cameraTransform = Camera.main.transform;
        transform.position = new Vector3(transform.position.x, 3f, transform.position.z);
        
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        
        // Impide rotación por físicas, solo permite rotación controlada por script
        rb.constraints = RigidbodyConstraints.FreezeRotation; 
    }

    void Update()
    {
        if (isDead)
        {
            movementDirection = Vector3.zero;
            return;
        }

        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0;
        camRight.y = 0;
        
        movementDirection = (camForward.normalized * moveVertical + camRight.normalized * moveHorizontal).normalized;

        gameOver();
        inputManager();
    }

    void FixedUpdate()
    {
        if (isDead)
        {
            rb.velocity = Vector3.zero;
            return;
        }
        
        // Mantiene velocidad Y para la levitación, aplica movimiento horizontal
        Vector3 targetVelocity = movementDirection * speed;
        targetVelocity.y = rb.velocity.y;
        rb.velocity = targetVelocity;

        // Rota hacia la dirección del movimiento
        if (movementDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movementDirection);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
        }
    }
    public void gameOver()
    {
        if (transform.position.y < minDistance)
        {
            isDead = true;
            GameManager.instance.GameOver(false);
            gameObject.SetActive(false);
        }
    }

    public void shootProjectile()
    {
        if (projectile != null && posProjectile != null)
        {
            nextFireTime = Time.time + fireRate;
            Instantiate(projectile, posProjectile.transform.position, transform.rotation);
        }
    }

    public void inputManager()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            shootProjectile();
        }
    }
    
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            GameManager.instance.PlayerHitByEnemy();
            
            EnemyController enemy = collision.gameObject.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.Die();
            }
            else
            {
                Destroy(collision.gameObject);
            }
        }
    }
}