using UnityEngine;

[CreateAssetMenu(menuName = "FSM/Conditions/PlayerTooFar")]
public class PlayerTooFarCondition : Condition
{
    [Header("Distancia máxima antes de perder al jugador")]
    public float maxDistance = 10f;

    public override bool Check(StateMachine fsm)
    {
        Transform player = fsm.blackboard.Get<Transform>("Player");

        if (player == null)
        {
            Debug.LogWarning($"{fsm.name}: Player no asignado en Blackboard.");
            return false;
        }

        float dist = Vector3.Distance(fsm.transform.position, player.position);
        Debug.DrawLine(fsm.transform.position, player.position, Color.red);

        bool tooFar = dist > maxDistance;
        if (tooFar)
            Debug.Log($"{fsm.name}: Jugador demasiado lejos ({dist:F1} > {maxDistance}).");

        return tooFar;
    }
}