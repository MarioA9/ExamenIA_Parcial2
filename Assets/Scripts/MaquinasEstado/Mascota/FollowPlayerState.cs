using UnityEngine;

[CreateAssetMenu(menuName = "FSM/States/FollowPlayerState")]
public class FollowPlayerState : State
{
    public float speed = 3f;

    public override void EnterState(StateMachine fsm)
    {
        Debug.Log("Entró al estado: Seguir al Player");
    }

    public override void UpdateState(StateMachine fsm)
    {
        Transform player = fsm.blackboard.Get<Transform>("Player");
        if (player == null) return;

        Vector3 direction = (player.position - fsm.transform.position).normalized;
        fsm.transform.position += direction * speed * Time.deltaTime;

        // Opcional: orienta hacia el jugador
        if (direction != Vector3.zero)
            fsm.transform.forward = Vector3.Lerp(fsm.transform.forward, direction, Time.deltaTime * 5f);
    }

    public override void ExitState(StateMachine fsm)
    {
        Debug.Log("Saliendo del estado: Seguir al Player");
    }
}