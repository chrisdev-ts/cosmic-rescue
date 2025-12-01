using System.Collections;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 4f, -8f);
    public float rotationSpeed = 2.0f;
    public float smoothSpeed = 15f;

    void LateUpdate()
    {
        if (target == null) return;

        // Solo permite rotación con clic derecho mantenido
        if (Input.GetMouseButton(1))
        {
            float horizontalInput = Input.GetAxis("Mouse X") * rotationSpeed;
            offset = Quaternion.AngleAxis(horizontalInput, Vector3.up) * offset;
        }

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.LookAt(target.position);
    }

    public void StartShake(float duration, float magnitude)
    {
        StartCoroutine(Shake(duration, magnitude));
    }

    private IEnumerator Shake(float duration, float magnitude)
    {
        Vector3 originalPos = transform.position;
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            
            // Shake aditivo para no interferir con el seguimiento de la cámara
            transform.position += new Vector3(x, y, 0); 
            elapsed += Time.deltaTime;
            yield return null;
        }
    }
}