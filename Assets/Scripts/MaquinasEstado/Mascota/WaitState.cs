using UnityEngine;

[CreateAssetMenu(menuName = "FSM/States/WaitState")]
public class WaitState : State
{
    public float waitTime = 3f;
    private float timer;

    public override void EnterState(StateMachine fsm)
    {
        timer = 0f;
        Debug.Log("Entró al estado: Esperar");
    }

    public override void UpdateState(StateMachine fsm)
    {
        timer += Time.deltaTime;
        fsm.blackboard.Set("WaitTimer", timer); // 👈 Guardamos el tiempo actual en el Blackboard
    }

    public override void ExitState(StateMachine fsm)
    {
        Debug.Log("Saliendo del estado: Esperar");
    }
}