using UnityEngine;
using System.Collections;

public class BossController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float waitTime = 1.5f;

    [Header("Wall Detection (Raycast)")]
    [SerializeField] private Vector2 rayOffset = new Vector2(0.5f, 0f); // Posición inicial respecto al centro del boss
    [SerializeField] private float rayLength = 0.8f;                    // Largo del rayo
    [SerializeField] private LayerMask wallLayer;

    private int direction = 1; // 1 = derecha, -1 = izquierda

    void Start()
    {
        StartCoroutine(MovementRoutine());
    }

    IEnumerator MovementRoutine()
    {
        while (true)
        {
            // 1. Fase de espera: frenamos al boss en el eje X
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            yield return new WaitForSeconds(waitTime);

            // 2. Fase de avance: aplicamos velocidad directa hasta detectar el muro
            while (!IsTouchingWall())
            {
                rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
                yield return new WaitForFixedUpdate();
            }

            // 3. Al detectar el muro: detenemos el movimiento e invertimos la dirección
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            direction *= -1;
        }
    }

    // Calcula el punto exacto de origen aplicando el offset según hacia dónde mira el boss
    Vector2 GetRayOrigin()
    {
        Vector2 adjustedOffset = new Vector2(rayOffset.x * direction, rayOffset.y);
        return (Vector2)transform.position + adjustedOffset;
    }

    bool IsTouchingWall()
    {
        Vector2 origin = GetRayOrigin();
        Vector2 rayDirection = Vector2.right * direction;

        // Lanza el rayo desde el origen ajustado buscando únicamente la capa Wall
        RaycastHit2D hit = Physics2D.Raycast(origin, rayDirection, rayLength, wallLayer);
        return hit.collider != null;
    }

    // Dibuja el punto de origen (esfera) y el rayo (línea) en la ventana Scene
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector2 origin = GetRayOrigin();
        Vector2 endPoint = origin + (Vector2.right * direction * rayLength);

        Gizmos.DrawWireSphere(origin, 0.08f); // Marca dónde nace el rayo
        Gizmos.DrawLine(origin, endPoint);     // Muestra el largo y dirección del rayo
    }
}
