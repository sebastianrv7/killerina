using UnityEngine;
using System.Collections;

public class BossController : MonoBehaviour
{

    public enum BossState
    {
        Idle,
        DashAttack
    }

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;

    [Header("State & Idle Settings")]
    [SerializeField] private BossState currentState = BossState.Idle;
    [SerializeField] private float idleDuration = 1.5f;

    [Header("Dash Attack Settings")]
    [SerializeField] private float dashSpeed = 8f;    

    [Header("Wall Detection (Raycast)")]
    [SerializeField] private Vector2 rayOffset = new Vector2(0.5f, 0f); // Posición inicial respecto al centro del boss
    [SerializeField] private float rayLength = 0.8f;                    // Largo del rayo
    [SerializeField] private LayerMask wallLayer;

    private int direction = 1; // 1 = derecha, -1 = izquierda

    void Start()
    {
        StartCoroutine(BossBrainRoutine());
    }

    // Bucle principal que ejecuta el estado actual y pasa al siguiente al terminar
    IEnumerator BossBrainRoutine()
    {
        while (true)
        {
            switch (currentState)
            {
                case BossState.Idle:
                    yield return StartCoroutine(IdleState());
                    break;

                case BossState.DashAttack:
                    yield return StartCoroutine(DashAttackState());
                    break;
            }
        }
    }

    

    // ESTADO IDLE: Se detiene, espera un tiempo y elige la siguiente acción
    IEnumerator IdleState()
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        yield return new WaitForSeconds(idleDuration);

        DecideNextAction();
    }

    // Lógica de decisión (por ahora solo elige embestir)
    void DecideNextAction()
    {
        // Cuando añadas más ataques, aquí usarás Random.Range o condiciones (ej. distancia al jugador)
        currentState = BossState.DashAttack;
    }

    // ACCIÓN 1 (EMBESTIDA): Avanza hasta chocar con un muro y vuelve a Idle
    IEnumerator DashAttackState()
    {
        while (!IsTouchingWall())
        {
            rb.linearVelocity = new Vector2(direction * dashSpeed, rb.linearVelocity.y);
            yield return new WaitForFixedUpdate();
        }

        // Al chocar con el muro: frena, invierte dirección y regresa a Idle
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        direction *= -1;
        currentState = BossState.Idle;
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
