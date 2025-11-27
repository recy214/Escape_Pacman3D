using UnityEngine;

public class Creditos : MonoBehaviour
{
    public GameObject panelCreditos;

    // Llamado por el botón "Créditos"
    public void AbrirCreditos()
    {
        Debug.Log("Abriendo créditos...");
        panelCreditos.SetActive(true);
    }

    // Llamado por el botón "Volver"
    public void CerrarCreditos()
    {
        Debug.Log("Cerrando créditos...");
        panelCreditos.SetActive(false);
    }
}
