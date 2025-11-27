using UnityEngine;

public class tpsinsonido : MonoBehaviour
{
    public Transform destino;
    private static float ultimoTeleportGlobal = -999f;
    public float cooldownTiempo = 0.3f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && Time.time - ultimoTeleportGlobal > cooldownTiempo)
        {
            Debug.Log("Player tocó el teleport");
            other.transform.position = destino.position;
            ultimoTeleportGlobal = Time.time;
        }
    }
}