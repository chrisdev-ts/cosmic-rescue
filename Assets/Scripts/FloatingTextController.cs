using UnityEngine;
using TMPro;

public class FloatingTextController : MonoBehaviour
{
    public float moveSpeed = 60f;
    public float fadeSpeed = 1f;
    public float fontSize = 36f;
    private TextMeshProUGUI textMesh;
    private Color textColor;

    void Awake()
    {
        textMesh = GetComponentInChildren<TextMeshProUGUI>();
        
        if (textMesh != null)
        {
            textMesh.fontSize = fontSize;
            textMesh.fontStyle = FontStyles.Bold;
            textMesh.enableAutoSizing = false;
            textMesh.alignment = TextAlignmentOptions.Center;
            
            // Configurar contenedor centrado con ancho suficiente para evitar saltos de línea
            RectTransform rectTransform = textMesh.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                rectTransform.sizeDelta = new Vector2(400f, rectTransform.sizeDelta.y);
                rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                rectTransform.pivot = new Vector2(0.5f, 0.5f);
                rectTransform.anchoredPosition = Vector2.zero;
            }
        }
        
        Destroy(gameObject, 2.5f);
    }

    void Update()
    {
        transform.position += new Vector3(0, moveSpeed * Time.deltaTime, 0);

        if (textMesh != null)
        {
            textColor = textMesh.color;
            textColor.a -= fadeSpeed * Time.deltaTime;
            textMesh.color = textColor;
        }
    }
    public void SetText(string text, Color color)
    {
        if (textMesh == null)
        {
            textMesh = GetComponentInChildren<TextMeshProUGUI>();
        }
        
        textMesh.text = text;
        textMesh.color = color;
        
        // Reaplica configuraciones para garantizar consistencia
        textMesh.fontSize = fontSize;
        textMesh.fontStyle = FontStyles.Bold;
        textMesh.enableAutoSizing = false;
        textMesh.alignment = TextAlignmentOptions.Center;
        
        RectTransform rectTransform = textMesh.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.sizeDelta = new Vector2(400f, rectTransform.sizeDelta.y);
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = Vector2.zero;
        }
    }
}