using UnityEngine;


public class GhostInky : GhostBase
{
    public Transform blinky;

    protected override void ChasePlayer()
    {
        if (!blinky)
        {
            base.ChasePlayer();
            return;
        }

        // Calcula un punto detrás del jugador desde la posición de Blinky
        Vector3 direction = (player.position - blinky.position).normalized;
        Vector3 flankPosition = player.position + direction * 3f;
        agent.SetDestination(flankPosition);
    }
}
