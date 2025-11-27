using UnityEngine;

public class GhostBlinky : GhostBase
{
    protected override void ChasePlayer()
    {
        // Persigue directamente
        agent.SetDestination(player.position);
    }
}
