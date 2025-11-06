using UnityEngine;

[CreateAssetMenu(menuName = "FSM/Conditions/PlayerCloseCondition")]
public class PlayerCloseCondition : Condition
{
    [Tooltip("Distancia máxima para considerar que el jugador está cerca.")]
    public float closeDistance = 5f;

    public override bool Check(StateMachine fsm)
    {
        Transform player = fsm.blackboard.Get<Transform>("Player");
        if (player == null) return false;

        float distance = Vector3.Distance(fsm.transform.position, player.position);
        return distance <= closeDistance;
    }
}
