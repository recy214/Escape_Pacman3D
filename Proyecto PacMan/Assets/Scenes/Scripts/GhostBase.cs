using UnityEngine;
using UnityEngine.AI;

public class GhostBase : MonoBehaviour
{
    [Header("Referencias")]
    public Transform player;
    public Transform home;
    protected PlayerController playerScript;
    protected NavMeshAgent agent;

    [Header("Parámetros")]
    public float detectionRange = 4f;
    public float normalSpeed = 3.5f;
    public float chaseSpeed = 5f;
    public float updateRate = 0.2f;

    [Header("Estados del Fantasma")]
    public bool isScared = false;   // Cuando Pac-Man está invencible
    public bool isDead = false;     // Cuando Pac-Man come un fantasma
    public float deadSpeed = 7f;    // Velocidad para regresar rápido al home

    protected bool isChasing;
    protected bool wasInvincible;
    protected float timer;

    protected virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        playerScript = FindFirstObjectByType<PlayerController>();

        if (!player) Debug.LogError($"{name}: Falta asignar el Transform del Player");
        if (!home) Debug.LogError($"{name}: Falta asignar el Transform de Home");
        if (!playerScript) Debug.LogError("No se encontró PlayerController en la escena");

        agent.speed = normalSpeed;
    }

    protected virtual void Update()
    {
        if (!agent.isOnNavMesh) return;
        if (player == null || home == null || playerScript == null) return;

        timer += Time.deltaTime;
        if (timer >= updateRate)
        {
            timer = 0f;
            UpdateBehavior();
        }

        // Detecta cambio de estado de invencibilidad
        if (playerScript.isInv != wasInvincible)
        {
            wasInvincible = playerScript.isInv;
            UpdateBehavior();
        }
    }

    protected virtual void UpdateBehavior()
    {
        if (isDead)
    {
        // ⚰️ Fantasma muerto regresando al home
        agent.speed = deadSpeed;
        agent.SetDestination(home.position);

        // Cuando llegue se revive
        if (agent.remainingDistance < 0.3f)
            ReviveGhost();

        return;
    }

    if (playerScript.isInv)
    {
        // 😱 Fantasma asustado
        isScared = true;
        agent.speed = normalSpeed * 0.6f;
        agent.SetDestination(home.position);
        return;
    }
    else
    {
        isScared = false;
    }

    // 😈 Modo normal
    float distance = Vector3.Distance(player.position, transform.position);

    if (distance < detectionRange)
    {
        isChasing = true;
        agent.speed = chaseSpeed;
        ChasePlayer();
    }
    else
    {
        isChasing = false;
        Patrol();
    }
}


    protected virtual void ChasePlayer()
    {
        agent.SetDestination(player.position);
    }

    protected virtual void Patrol()
    {
        if (!agent.hasPath || agent.remainingDistance < 0.5f)
    {
        Vector3 randomDirection = Random.insideUnitSphere * 8f; // radio de patrulla
        randomDirection += transform.position;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, 8f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
    }

    // 🔍 Debug visual
    protected virtual void OnDrawGizmos()
    {
        if (agent != null && agent.hasPath)
        {
            Gizmos.color = (playerScript != null && playerScript.isInv) ? Color.cyan : Color.red;
            Vector3 prevCorner = transform.position;
            foreach (Vector3 corner in agent.path.corners)
            {
                Gizmos.DrawLine(prevCorner, corner);
                Gizmos.DrawSphere(corner, 0.15f);
                prevCorner = corner;
            }
        }
    }
    public void KillGhost()
{
    isDead = true;
    isScared = false;

    // Fantasma se pone en modo fantasma muerto (puedes cambiar material o animación)
    agent.speed = deadSpeed;
    agent.SetDestination(home.position);

    // Quita la colisión para evitar interacciones extra
    GetComponent<Collider>().enabled = false;

    Debug.Log(name + " fue comido por Pac-Man");
}

public void ReviveGhost()
{
    isDead = false;
    isScared = false;

    // Reactiva la colisión
    GetComponent<Collider>().enabled = true;

    // Reanudar comportamiento normal
    agent.speed = normalSpeed;

    Debug.Log(name + " ha revivido en Home");
}
    private void OnTriggerEnter(Collider other){
        if (!other.CompareTag("Player")) return;

        if (playerScript.isInv && !isDead)
        {
            // 💀 Fantasma comido por Pac-Man
            KillGhost();
        }
        else if (!playerScript.isInv)
        {
            // 😵 Pac-Man muere
            GameManager.instance.Perder();
        }
    }
}