
using UnityEngine;
public class Ketchup : MonoBehaviour
{
    private bool isCollected = false;

    public bool IsCollected => isCollected;

    public bool TryCollect(
        PlayerController player,
        float collectDistance
    )
    {
        if (isCollected || !gameObject.activeInHierarchy)
        {
            return false;
        }

        // Convertir la posicion de la botella
        // a las coordenadas locales de GameWorld
        Vector3 ketchupPosition =
            player.transform.parent.InverseTransformPoint(
                transform.position
            );

        Vector3 playerPosition =
            player.transform.localPosition;

        // Calcular la distancia horizontal
        float distanceX =
            ketchupPosition.x - playerPosition.x;

        float distanceZ =
            ketchupPosition.z - playerPosition.z;

        float distance = Mathf.Sqrt(
            distanceX * distanceX +
            distanceZ * distanceZ
        );

        // Comprobar si Pikachu esta cerca
        if (distance <= collectDistance)
        {
            Collect();

            return true;
        }

        return false;
    }

    private void Collect()
    {
        isCollected = true;

        // Ocultar la botella
        gameObject.SetActive(false);
    }

    public void ResetKetchup()
    {
        isCollected = false;

        // Recuperar la botella
        gameObject.SetActive(true);
    }
}
