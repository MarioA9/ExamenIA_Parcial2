using UnityEngine;

[CreateAssetMenu(menuName = "IA/States/EscapeState")]
public class EscapeState : State
{
    public float moveSpeed = 7f;
    public float safeDistance = 30f;

    public override void EnterState(StateMachine fsm)
    {
        Debug.Log($"{fsm.name} → Escapando de los depredadores!");
    }

    public override void UpdateState(StateMachine fsm)
    {
        GameObject[] predators = GameObject.FindGameObjectsWithTag("Predator");
        if (predators.Length == 0)
        {
            fsm.blackboard.Set("PredatorNearby", false);
            return;
        }

        // Calcular promedio de posición
        Vector3 avg = Vector3.zero;
        foreach (var p in predators) avg += p.transform.position;
        avg /= predators.Length;

        Vector3 dir = (fsm.transform.position - avg).normalized;
        fsm.transform.position += dir * moveSpeed * Time.deltaTime;

        if (Vector3.Distance(fsm.transform.position, avg) > safeDistance)
        {
            fsm.blackboard.Set("PredatorNearby", false);
        }
    }

    public override void CheckTransitions(StateMachine fsm)
    {
        if (!fsm.blackboard.Get<bool>("PredatorNearby"))
        {
            fsm.ChangeState(fsm.blackboard.Get<State>("WanderState"));
        }
    }

    public override void ExitState(StateMachine fsm)
    {
        Debug.Log($"{fsm.name} → Sale de EscapeState");
    }
}
