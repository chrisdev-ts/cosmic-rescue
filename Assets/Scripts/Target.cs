using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    // Una lista estática que contendrá todos los objetivos activos en la escena.
    public static List<Target> AllTargets = new List<Target>();

    void OnEnable()
    {
        // Cuando el objeto se active, se añade a la lista.
        if (!AllTargets.Contains(this))
        {
            AllTargets.Add(this);
        }
    }

    void OnDisable()
    {
        // Cuando el objeto se desactive o destruya, se elimina de la lista.
        AllTargets.Remove(this);
    }
}