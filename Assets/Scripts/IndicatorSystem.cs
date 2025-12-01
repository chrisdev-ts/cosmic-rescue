using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IndicatorSystem : MonoBehaviour
{
    [Header("Configuración")]
    public GameObject indicatorPrefab; // El prefab del icono (flecha)
    public float screenMargin = 0.05f; // Margen para que el icono no se pegue al borde

    private Dictionary<Target, Image> indicators = new Dictionary<Target, Image>();
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void LateUpdate()
    {
        // Actualizamos la lista de indicadores basándonos en los objetivos activos
        UpdateIndicatorList();

        // Iteramos sobre cada objetivo para posicionar su indicador
        foreach (Target target in Target.AllTargets)
        {
            if (indicators.ContainsKey(target))
            {
                UpdateIndicatorPosition(target, indicators[target]);
            }
        }
    }

    void UpdateIndicatorList()
    {
        // Crear indicadores para nuevos objetivos
        foreach (Target target in Target.AllTargets)
        {
            if (!indicators.ContainsKey(target))
            {
                GameObject newIndicatorGO = Instantiate(indicatorPrefab, transform);
                indicators[target] = newIndicatorGO.GetComponent<Image>();
            }
        }

        // Limpiar indicadores de objetivos destruidos
        List<Target> targetsToRemove = new List<Target>();
        foreach (var indicatorPair in indicators)
        {
            if (!Target.AllTargets.Contains(indicatorPair.Key))
            {
                Destroy(indicatorPair.Value.gameObject);
                targetsToRemove.Add(indicatorPair.Key);
            }
        }
        foreach (Target target in targetsToRemove)
        {
            indicators.Remove(target);
        }
    }

    void UpdateIndicatorPosition(Target target, Image indicator)
    {
        // Convierte la posición del objetivo en el mundo a una posición en la pantalla
        Vector3 viewportPos = mainCamera.WorldToViewportPoint(target.transform.position);

        // Si el objetivo está dentro del cono de visión de la cámara...
        bool isOnScreen = viewportPos.z > 0 && viewportPos.x > 0 && viewportPos.x < 1 && viewportPos.y > 0 && viewportPos.y < 1;

        if (isOnScreen)
        {
            // ...lo ocultamos.
            indicator.enabled = false;
        }
        else
        {
            // ...si no, lo mostramos y lo posicionamos.
            indicator.enabled = true;

            // Fijamos la posición del indicador en el borde de la pantalla
            Vector3 screenEdgePos = new Vector3(
                Mathf.Clamp(viewportPos.x, screenMargin, 1 - screenMargin),
                Mathf.Clamp(viewportPos.y, screenMargin, 1 - screenMargin),
                0
            );
            indicator.rectTransform.anchorMin = screenEdgePos;
            indicator.rectTransform.anchorMax = screenEdgePos;
            indicator.rectTransform.anchoredPosition = Vector2.zero;

            // Calculamos el ángulo para que la flecha apunte hacia el objetivo
            Vector3 directionToTarget = target.transform.position - mainCamera.transform.position;
            float angle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg - 90f;
            
            // Proyectamos la dirección en el plano de la cámara
            Vector3 projectedDirection = Vector3.ProjectOnPlane(directionToTarget, mainCamera.transform.forward);
            Quaternion rotation = Quaternion.LookRotation(mainCamera.transform.forward, projectedDirection);
            
            indicator.rectTransform.rotation = rotation;
        }
    }
}