using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(menuName = "IA/States/ChasePreyState")]
public class ChasePreyState : State
{
    public float moveSpeed = 6f;
    public float loseDistance = 40f;

    public override void EnterState(StateMachine fsm)
    {
        Debug.Log($"{fsm.name} → Entra en ChasePreyState");

        var agent = fsm.GetComponent<NavMeshAgent>();
        if (agent == null)
            agent = fsm.gameObject.AddComponent<NavMeshAgent>();

        agent.speed = moveSpeed;
        agent.stoppingDistance = 3f;
    }

    public override void UpdateState(StateMachine fsm)
    {
        var agent = fsm.GetComponent<NavMeshAgent>();
        if (agent == null) return;

        Vector3 preyPos = fsm.blackboard.Get<Vector3>("PreyPosition");
        if (preyPos == Vector3.zero) return;

        agent.SetDestination(preyPos);

        float dist = Vector3.Distance(fsm.transform.position, preyPos);

        if (dist < 5f)
            fsm.blackboard.Set("PreyCaptured", true);

        if (dist > loseDistance)
        {
            fsm.blackboard.Set("PreyDetected", false);
            fsm.ChangeState(fsm.blackboard.Get<State>("SearchPreyState"));
        }
    }

    public override void CheckTransitions(StateMachine fsm)
    {
        bool preyLost = !fsm.blackboard.Get<bool>("PreyDetected");
        if (preyLost)
            fsm.ChangeState(fsm.blackboard.Get<State>("SearchPreyState"));
    }

    public override void ExitState(StateMachine fsm)
    {
        Debug.Log($"{fsm.name} → Sale de ChasePreyState");
    }
}
