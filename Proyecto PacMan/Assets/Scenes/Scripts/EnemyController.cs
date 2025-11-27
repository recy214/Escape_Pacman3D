using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    
    public Transform player;
    public Transform home;
    
    public float updateRate = 0.2f;
    
    private PlayerController playerScript;
    private NavMeshAgent enemy;
    private float timer;
    private bool wasInvincible; // Para detectar cambios de estado

    void Start()
    {
        playerScript = FindFirstObjectByType<PlayerController>();
        enemy = GetComponent<NavMeshAgent>();
        
        // Validaciones importantes
        if (player == null)
        {
            Debug.LogError("¡Falta asignar el Transform del Player en " + gameObject.name + "!");
        }
        
        if (home == null)
        {
            Debug.LogError("¡Falta asignar el Transform de Home en " + gameObject.name + "!");
        }
        
        if (playerScript == null)
        {
            Debug.LogError("¡No se encontró PlayerController en la escena!");
        }
    }

    void Update()
    {
        // Solo actualiza el destino periódicamente
        timer += Time.deltaTime;
        
        if (timer >= updateRate)
        {
            timer = 0f;
            EnemyMove();
        }
        
        // Detecta cambios de estado inmediatamente para reaccionar rápido
        if (playerScript != null && playerScript.isInv != wasInvincible)
        {
            wasInvincible = playerScript.isInv;
            EnemyMove(); // Actualiza inmediatamente al cambiar de estado
        }
    }
    
    void EnemyMove()
    {
        // Verifica que el agente esté en el NavMesh
        if (!enemy.isOnNavMesh)
        {
            Debug.LogWarning(gameObject.name + " no está sobre el NavMesh!");
            return;
        }
        
        // Verifica que tengamos las referencias necesarias
        if (playerScript == null || player == null || home == null)
            return;
        
        // Cambia el destino según el estado del jugador
        if (playerScript.isInv)
        {
            enemy.SetDestination(home.position);
        }
        else
        {
            enemy.SetDestination(player.position);
        }
    }
    
    // Para debugging - visualiza la ruta en la escena
    void OnDrawGizmos()
    {
        if (enemy != null && enemy.hasPath)
        {
            // Verde si va a casa, Rojo si persigue
            Gizmos.color = (playerScript != null && playerScript.isInv) ? Color.green : Color.red;
            
            Vector3 previousCorner = transform.position;
            foreach (Vector3 corner in enemy.path.corners)
            {
                Gizmos.DrawLine(previousCorner, corner);
                Gizmos.DrawSphere(corner, 0.15f);
                previousCorner = corner;
            }
        }
    }
}
