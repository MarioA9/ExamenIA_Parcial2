using UnityEngine;

[CreateAssetMenu(menuName = "FSM/States/ReturnHome")]
public class ReturnHomeState : State
{
    public override void EnterState(StateMachine fsm)
    {
        Debug.Log("Mascota: regresando a casa...");
    }

    public override void UpdateState(StateMachine fsm)
    {
        Vector3 home = fsm.blackboard.Get<Vector3>("HomePosition");
        fsm.LookAtSmooth(home);
        fsm.MoveTowards(home);
    }

    public override void ExitState(StateMachine fsm) { }
}