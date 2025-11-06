using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(menuName = "IA/States/WanderState")]
public class WanderState : State
{
    public float moveSpeed = 3f;
    public float directionChangeInterval = 2f;
    public float detectPredatorRadius = 15f;
    private float directionTimer;

    public override void EnterState(StateMachine fsm)
    {
        Debug.Log($"{fsm.name} → Explorando libremente");

        // Asegurar que tiene NavMeshAgent
        var agent = fsm.GetComponent<NavMeshAgent>();
        if (agent == null)
            agent = fsm.gameObject.AddComponent<NavMeshAgent>();

        agent.speed = moveSpeed;
        agent.stoppingDistance = 0;
        agent.autoBraking = false;

        PickNewDestination(fsm, agent);
    }

    public override void UpdateState(StateMachine fsm)
    {
        var agent = fsm.GetComponent<NavMeshAgent>();
        if (agent == null) return;

        directionTimer -= Time.deltaTime;
        if (directionTimer <= 0f || !agent.hasPath || agent.remainingDistance < 1f)
            PickNewDestination(fsm, agent);

        // Detección de depredadores
        Collider[] hits = Physics.OverlapSphere(fsm.transform.position, detectPredatorRadius);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Predator"))
            {
                fsm.blackboard.Set("PredatorNearby", true);
                return;
            }
        }
        fsm.blackboard.Set("PredatorNearby", false);
    }

    public override void CheckTransitions(StateMachine fsm)
    {
        if (fsm.blackboard.Get<bool>("PredatorNearby"))
            fsm.ChangeState(fsm.blackboard.Get<State>("EscapeState"));
    }

    public override void ExitState(StateMachine fsm)
    {
        Debug.Log($"{fsm.name} → Sale de WanderState");
    }

    private void PickNewDestination(StateMachine fsm, NavMeshAgent agent)
    {
        Vector3 randomDir = Random.insideUnitSphere * 10f;
        randomDir += fsm.transform.position;

        if (NavMesh.SamplePosition(randomDir, out NavMeshHit hit, 10f, NavMesh.AllAreas))
            agent.SetDestination(hit.position);

        directionTimer = directionChangeInterval;
    }
}
