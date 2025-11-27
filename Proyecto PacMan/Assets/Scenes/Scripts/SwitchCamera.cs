using UnityEngine;

public class SwitchCamera : MonoBehaviour
{
     [Header("Posiciones de Cámara")]
    public Transform firstPersonPosition;
    public Transform thirdPersonPosition;
    
    [Header("Configuración")]
    public KeyCode switchKey = KeyCode.C;
    public float transitionSpeed = 5f;
    
    [Header("Detección de Colisiones - Tercera Persona")]
    public LayerMask collisionLayers;
    public float tpsCameraRadius = 0.3f;
    public float tpsCollisionPadding = 0.2f;
    
    [Header("Detección de Colisiones - Primera Persona")]
    public LayerMask fpsCollisionLayers;
    public float fpsCameraRadius = 0.15f; // Más pequeño
    public float fpsCollisionPadding = 0.1f;
    
    [Header("General")]
    public float minDistance = 0.2f;
    public float collisionRecoverySpeed = 5f;
    
    private Transform targetPosition;
    private bool isFirstPerson = false;
    private Transform player;
    private float currentDistance;

    void Start()
    {
        targetPosition = thirdPersonPosition;
        player = thirdPersonPosition.parent;
        currentDistance = Vector3.Distance(player.position, thirdPersonPosition.position);
    }

    void Update()
    {
        if (Input.GetKeyDown(switchKey))
        {
            SwitcherCamera();
        }
        
        UpdateCameraPosition();
    }

    void SwitcherCamera()
    {
        isFirstPerson = !isFirstPerson;
        targetPosition = isFirstPerson ? firstPersonPosition : thirdPersonPosition;
        currentDistance = Vector3.Distance(player.position, targetPosition.position);
    }

    void UpdateCameraPosition()
    {
        Vector3 desiredPosition = targetPosition.position;
        Quaternion desiredRotation = targetPosition.rotation;
        
        // Obtener parámetros según la vista actual
        float radius = isFirstPerson ? fpsCameraRadius : tpsCameraRadius;
        float padding = isFirstPerson ? fpsCollisionPadding : tpsCollisionPadding;
        
        float idealDistance = Vector3.Distance(player.position, targetPosition.position);
        Vector3 direction = (targetPosition.position - player.position).normalized;
        float safeDistance = CheckCollisionDistance(player.position, direction, idealDistance, radius, padding);
        
        currentDistance = Mathf.Lerp(currentDistance, safeDistance, Time.deltaTime * collisionRecoverySpeed);
        desiredPosition = player.position + direction * currentDistance;
        
        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * transitionSpeed);
        transform.rotation = Quaternion.Lerp(transform.rotation, desiredRotation, Time.deltaTime * transitionSpeed);
    }

    float CheckCollisionDistance(Vector3 from, Vector3 direction, float maxDistance, float radius, float padding)
    {
        RaycastHit hit;
        
        // Choose the correct layer mask based on the current view
        int layerMask = (isFirstPerson ? fpsCollisionLayers : collisionLayers).value;
        
        // Perform the SphereCast using the selected layer mask and ignore trigger colliders
        if (Physics.SphereCast(from, radius, direction, out hit, maxDistance, layerMask, QueryTriggerInteraction.Ignore))
        {
            return Mathf.Max(hit.distance - padding, minDistance);
        }
        
        return maxDistance;
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying || player == null) return;
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(player.position, transform.position);
        
        float radius = isFirstPerson ? fpsCameraRadius : tpsCameraRadius;
        Gizmos.color = isFirstPerson ? Color.blue : Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
