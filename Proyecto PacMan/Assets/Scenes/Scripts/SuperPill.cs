using UnityEngine;

public class SuperPill : MonoBehaviour
{
    public AudioClip powerUpSound;
    
    private PlayerController playerScript;
    private bool wasCollected = false;

    void Start()
    {
        playerScript = FindFirstObjectByType<PlayerController>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (wasCollected) return;

        if (other.CompareTag("Player"))
        {
            wasCollected = true;

            if (playerScript != null)
                playerScript.ActivateInvincibility();

            // Sonido independiente
            if (powerUpSound != null)
            {
                AudioSource.PlayClipAtPoint(powerUpSound, transform.position);
            }

            Debug.Log("TOCADO por: " + other.name);

            // 🔥 Destruye SOLO el objeto visual inmediatamente
            Destroy(gameObject, 0.01f);
        }
    }
}