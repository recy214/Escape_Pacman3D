using UnityEngine;

public class Fruta : MonoBehaviour
{
    [Header("Configuración de Sonido")]
    [SerializeField] private AudioClip sonidoRecoleccion;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Reproducir sonido si existe
            if (sonidoRecoleccion != null)
            {
                AudioSource.PlayClipAtPoint(sonidoRecoleccion, transform.position);
            }
            
            GameManager.instance.AgregarFruta();
            Destroy(gameObject);
        }
    }
}