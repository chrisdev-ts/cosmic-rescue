using UnityEngine;

public class InstructionsController : MonoBehaviour
{
    void Start()
    {
        // Pausamos el juego. Ahora nada más lo reanudará.
        Time.timeScale = 0f;
    }

    void Update()
    {
        // Esperamos a que el jugador presione cualquier tecla o haga clic.
        if (Input.anyKeyDown || Input.GetMouseButtonDown(0))
        {
            // Reanudamos el juego.
            Time.timeScale = 1f;

            // Y desactivamos este panel.
            gameObject.SetActive(false);
        }
    }
}