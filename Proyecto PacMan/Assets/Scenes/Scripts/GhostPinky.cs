using UnityEngine;

public class GhostPinky : GhostBase
{
   public float predictionDistance = 4f;

    protected override void ChasePlayer()
    {
        Vector3 predictedPosition = player.position + player.forward * predictionDistance;
        agent.SetDestination(predictedPosition);
    }
}
