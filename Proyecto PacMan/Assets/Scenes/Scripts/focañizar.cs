using UnityEngine;

public class Focalizar : MonoBehaviour
{
    // Objeto al que la cámara va a mirar
    public Transform objetoObjetivo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // Si hay un objetivo asignado, mirar hacia él
        if (objetoObjetivo != null)
        {
            transform.LookAt(objetoObjetivo);
        }
    }
}