using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]
public class ProjectileController : MonoBehaviour
{
    public float velocity;
    public GameObject effect;
    public AudioClip fireSound;
    public AudioClip impactSound;

    private Rigidbody rb;
    private AudioSource audioSource;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();

        if (fireSound != null)
        {
            audioSource.PlayOneShot(fireSound);
        }
        
        rb.velocity = transform.forward * velocity;
        Destroy(gameObject, 5f);
    }

    public void OnTriggerEnter(Collider other)
    {
        // PlayClipAtPoint persiste aunque el proyectil se destruya inmediatamente
        if (impactSound != null)
        {
            AudioSource.PlayClipAtPoint(impactSound, transform.position);
        }
        
        if (other.gameObject.CompareTag("Enemy"))
        {
            EnemyController enemy = other.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.Die();
                if (GameManager.instance != null)
                {
                    GameManager.instance.EnemyKilled();
                }
            }
        }
        
        if (effect != null)
        {
            Instantiate(effect, transform.position, Quaternion.identity);
        }

        // Se destruye al colisionar excepto con Player y Point (coleccionables)
        if (!other.gameObject.CompareTag("Player") && !other.gameObject.CompareTag("Point"))
        {
            Destroy(gameObject);
        }
    }
}