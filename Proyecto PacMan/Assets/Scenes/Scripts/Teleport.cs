using UnityEngine;

public class Teleporter : MonoBehaviour
{
    public Transform destino; // A dónde va a aparecer el jugador
    public AudioClip sonidoTeleport;
    private AudioSource audioSource;

    private void Start()
    {
        if(sonidoTeleport != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = sonidoTeleport;
            audioSource.playOnAwake = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.position = destino.position;
            if(audioSource != null)
            {
                audioSource.Play();
            }
        }
    }
}
