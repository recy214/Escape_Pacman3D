using UnityEngine;

public class GhostClyde : GhostBase
{
    public float retreatDistance = 5f;

    protected override void ChasePlayer()
    {
        float distance = Vector3.Distance(player.position, transform.position);
        if (distance < retreatDistance)
        {
            // Se aleja hacia el home si está muy cerca
            agent.SetDestination(home.position);
        }
        else
        {
            base.ChasePlayer();
        }
    }
}
