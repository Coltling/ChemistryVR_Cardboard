using UnityEngine;

public class PlanetScaleDiagnostic : MonoBehaviour
{
    [Header("Arraste os cinco planetas")]
    [SerializeField] private Transform[] planets;

    [ContextMenu("Diagnosticar escalas dos planetas")]
    private void DiagnosePlanets()
    {
        Debug.Log("========== INÍCIO DO DIAGNÓSTICO ==========");

        if (planets == null || planets.Length == 0)
        {
            Debug.LogError("O array Planets está vazio!");
            return;
        }

        Debug.Log("Quantidade de referências: " + planets.Length);

        foreach (Transform planet in planets)
        {
            if (planet == null)
            {
                Debug.LogError("Existe uma referência de planeta vazia!");
                continue;
            }

            Renderer[] renderers =
                planet.GetComponentsInChildren<Renderer>(true);

            if (renderers.Length == 0)
            {
                Debug.LogWarning(
                    planet.name + " não possui Renderer nos filhos.");
                continue;
            }

            Bounds combinedBounds = renderers[0].bounds;

            foreach (Renderer renderer in renderers)
            {
                combinedBounds.Encapsulate(renderer.bounds);
            }

            float largestDimension = Mathf.Max(
                combinedBounds.size.x,
                combinedBounds.size.y,
                combinedBounds.size.z
            );

            Debug.Log(
                "PLANETA: " + planet.name +
                "\nLocal Scale: " + planet.localScale +
                "\nLossy Scale: " + planet.lossyScale +
                "\nDimensões visuais: " + combinedBounds.size +
                "\nMaior dimensão: " + largestDimension.ToString("F4") +
                "\nRenderers encontrados: " + renderers.Length,
                planet
            );
        }

        Debug.Log("========== FIM DO DIAGNÓSTICO ==========");
    }
}