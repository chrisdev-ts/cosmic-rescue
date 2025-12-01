using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Lógica del Juego")]
    public int pointsToWin = 10;
    private int currentPoints = 0;
    public float totalTime = 60f;
    private float timeLeft;
    private bool isGameOver = false;

    [Header("Sonidos")]
    public AudioClip playerHurtSound;
    public AudioClip victorySound;
    public AudioClip defeatSound;
    public AudioSource backgroundMusic;
    private AudioSource audioSource;
    
    [Header("Referencias a la UI")]
    public TextMeshProUGUI pointsText;
    public TextMeshProUGUI timerText;
    public GameObject winPanel;
    public GameObject losePanel;
    public Image damageFlashPanel;
    public GameObject floatingTextPrefab;
    public Transform canvasTransform;

    private CameraController cameraController;
    private Transform playerTransform;
    private System.Collections.Generic.List<GameObject> activeFloatingTexts = new System.Collections.Generic.List<GameObject>();

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        cameraController = Camera.main.GetComponent<CameraController>();
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if(playerObject != null) playerTransform = playerObject.transform;
        
        timeLeft = totalTime;
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        // Time.timeScale = 1f;
        UpdatePointsUI();
    }

    void Update()
    {
        if (isGameOver) return;
        timeLeft -= Time.deltaTime;
        timerText.text = "Tiempo: " + Mathf.Max(0, timeLeft).ToString("F0");
        if (timeLeft <= 0) GameOver(false);
    }

    public void PlayerHitByEnemy()
    {
        if (isGameOver) return;

        timeLeft -= 1f;
        
        StartCoroutine(FlashScreen());
        if (cameraController != null) cameraController.StartShake(0.15f, 0.1f);
        if (playerHurtSound != null) audioSource.PlayOneShot(playerHurtSound);

        CreateFloatingText("-1 Astronauta", Color.red, Vector3.zero);
        CreateFloatingText("-1 Seg", Color.magenta, Vector3.zero);
        
        if (currentPoints <= 0)
        {
            GameOver(false);
        }
        else
        {
            currentPoints--;
            UpdatePointsUI();
        }
    }
    
        public void CollectAstronaut()
    {
        if(isGameOver) return;

        timeLeft += 2f;
        currentPoints++;
        UpdatePointsUI();
        
        CreateFloatingText("+1 Astronauta", Color.cyan, Vector3.zero);
        CreateFloatingText("+3 Seg", Color.yellow, Vector3.zero);

        if (currentPoints >= pointsToWin) GameOver(true);
    }

    public void EnemyKilled()
    {
        if(isGameOver) return;

        timeLeft += 2f;
        CreateFloatingText("+2 Seg", Color.green, Vector3.zero);
    }

    private void CreateFloatingText(string text, Color color, Vector3 positionOffset)
    {
        if (floatingTextPrefab == null || playerTransform == null || canvasTransform == null) return;
        
        // Limpia referencias nulas de textos ya destruidos
        activeFloatingTexts.RemoveAll(item => item == null);
        
        GameObject textInstance = Instantiate(floatingTextPrefab, canvasTransform);
        Vector3 screenPoint = Camera.main.WorldToScreenPoint(playerTransform.position);
        
        // Escalonado vertical para evitar superposición
        float verticalSpacing = 80f;
        float staggeredOffsetY = activeFloatingTexts.Count * verticalSpacing;
        Vector3 staggeredOffset = positionOffset + new Vector3(0, staggeredOffsetY, 0);
        Vector3 desiredPosition = screenPoint + staggeredOffset;
        
        // Limitar posición dentro del canvas
        RectTransform canvasRect = canvasTransform.GetComponent<RectTransform>();
        float margin = 200f;
        desiredPosition.x = Mathf.Clamp(desiredPosition.x, margin, canvasRect.rect.width - margin);
        desiredPosition.y = Mathf.Clamp(desiredPosition.y, margin, canvasRect.rect.height - margin);
        
        textInstance.transform.position = desiredPosition;
        textInstance.GetComponent<FloatingTextController>().SetText(text, color);
        activeFloatingTexts.Add(textInstance);
    }

    private IEnumerator FlashScreen()
    {
        Color flashColor = new Color(1f, 0f, 0f, 0.4f);
        damageFlashPanel.color = flashColor;
        float duration = 0.25f;
        float elapsedTime = 0f;
        while(elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            flashColor.a = Mathf.Lerp(0.4f, 0f, elapsedTime / duration);
            damageFlashPanel.color = flashColor;
            yield return null;
        }
    }
    
    void UpdatePointsUI()
    {
        pointsText.text = "Astronautas: " + Mathf.Max(0, currentPoints) + " / " + pointsToWin;
    }

    public void GameOver(bool playerWon)
    {
        if (isGameOver) return;
        isGameOver = true;
        Time.timeScale = 0f;

        // Parar la música de fondo
        if (backgroundMusic != null && backgroundMusic.isPlaying)
        {
            backgroundMusic.Stop();
        }

        if (playerWon)
        {
            if (victorySound != null) audioSource.PlayOneShot(victorySound);
            winPanel.SetActive(true);
        }
        else
        {
            if (defeatSound != null) audioSource.PlayOneShot(defeatSound);
            losePanel.SetActive(true);
        }

        // Iniciar cuenta regresiva para reinicio automático
        StartCoroutine(RestartCountdown());
    }

    // Corrutina para la cuenta regresiva del reinicio
    private IEnumerator RestartCountdown()
    {
        float countdownTime = 6f;
        GameObject currentCountdownText = null;
        
        while (countdownTime > 0)
        {
            // Destruir el texto anterior si existe
            if (currentCountdownText != null)
            {
                Destroy(currentCountdownText);
            }
            
            // Crear nuevo texto flotante centrado en pantalla
            string countdownMessage = "Nueva partida en: " + Mathf.Ceil(countdownTime).ToString("F0") + "s";
            currentCountdownText = CreateCountdownFloatingText(countdownMessage, Color.white);
            
            // Esperar 1 segundo usando tiempo real (no afectado por Time.timeScale)
            yield return new WaitForSecondsRealtime(1f);
            countdownTime -= 1f;
        }
        
        // Destruir el último texto antes de reiniciar
        if (currentCountdownText != null)
        {
            Destroy(currentCountdownText);
        }
        
        // Reiniciar el juego
        RestartGame();
    }
    
    // Función para crear texto flotante centrado para la cuenta regresiva
    private GameObject CreateCountdownFloatingText(string text, Color color)
    {
        if (floatingTextPrefab == null || canvasTransform == null) return null;
        
        GameObject textInstance = Instantiate(floatingTextPrefab, canvasTransform);
        
        // Posición centrada en la pantalla
        RectTransform canvasRect = canvasTransform.GetComponent<RectTransform>();
        Vector3 centerPosition = new Vector3(canvasRect.rect.width / 2f, canvasRect.rect.height / 2f, 0);
        
        textInstance.transform.position = centerPosition;
        
        // Configurar el texto
        FloatingTextController textController = textInstance.GetComponent<FloatingTextController>();
        if (textController != null)
        {
            textController.SetText(text, color);
            
            // Desactivar el movimiento y desvanecimiento para el texto de cuenta regresiva
            textController.moveSpeed = 0f;
            textController.fadeSpeed = 0f;
        }
        
        return textInstance;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}