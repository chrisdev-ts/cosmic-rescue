using UnityEngine;

public class PointController : MonoBehaviour
{
    public float rotationSpeed;
    public AudioSource audioSource;
    public AudioClip collectSound;
    public Vector2 rangeX;
    public Vector2 rangeZ;
    public float fixedY;
    public GameObject effect;
    void Start()
    {
        reposition();
    }

    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
    }

    public void reposition()
    {
        float randomX = Random.Range(rangeX.x, rangeX.y);
        float randomZ = Random.Range(rangeZ.x, rangeZ.y);
        transform.position = new Vector3(randomX, fixedY, randomZ);
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (audioSource != null && collectSound != null)
            {
                audioSource.PlayOneShot(collectSound);
            }
            
            if (effect != null)
            {
                GameObject effectInstance = Instantiate(effect, transform.position, Quaternion.identity);
                // Autodestrucción para limpiar efectos acumulados
                Destroy(effectInstance, 3f);
            }
            
            GameManager.instance.CollectAstronaut();
            
            reposition();
        }
    }
}