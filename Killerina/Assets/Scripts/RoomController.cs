using UnityEngine;
using Cinemachine;

public class RoomController : MonoBehaviour
{
    [Header("Cinemachine Setup")]
    [Tooltip("La cámara virtual asignada a ESTA sala específica.")]
    [SerializeField] private CinemachineVirtualCamera roomCamera;

    // Valores de prioridad estándar
    private const int PriorityActive = 20;
    private const int PriorityInactive = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Verificamos si el que entró es el jugador
        if (other.CompareTag("Player") && roomCamera != null)
        {
            // Al subir la prioridad, Cinemachine hace un paneo suave hacia esta cámara
            print("detectado");
            roomCamera.Priority = PriorityActive;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Al salir de la sala, bajamos su prioridad para que la cámara anterior o la global tome el control
        if (other.CompareTag("Player") && roomCamera != null)
        {
            roomCamera.Priority = PriorityInactive;
        }
    }
}
