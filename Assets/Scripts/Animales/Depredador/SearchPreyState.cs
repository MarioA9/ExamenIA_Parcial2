using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(menuName = "IA/States/SearchPreyState")]
public class SearchPreyState : State
{
    public float searchRadius = 20f;
    public float moveSpeed = 3f;
    private Transform targetPrey;

    public override void EnterState(StateMachine fsm)
    {
        Debug.Log($"{fsm.name} → Entró en estado SearchPreyState");

        var agent = fsm.GetComponent<NavMeshAgent>();
        if (agent == null)
            agent = fsm.gameObject.AddComponent<NavMeshAgent>();

        agent.speed = moveSpeed;
        PickNewDestination(fsm, agent);
    }

    public override void UpdateState(StateMachine fsm)
    {
        var agent = fsm.GetComponent<NavMeshAgent>();
        if (agent == null) return;

        // Si no tiene destino o llegó, busca nuevo punto
        if (!agent.hasPath || agent.remainingDistance < 1f)
            PickNewDestination(fsm, agent);

        GameObject[] preys = GameObject.FindGameObjectsWithTag("Prey");
        Transform nearest = null;
        float minDist = Mathf.Infinity;

        foreach (var prey in preys)
        {
            float dist = Vector3.Distance(fsm.transform.position, prey.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = prey.transform;
            }
        }

        if (nearest != null && minDist < searchRadius)
        {
            fsm.blackboard.Set("PreyDetected", true);
            fsm.blackboard.Set("PreyPosition", nearest.position);
            fsm.blackboard.Set("PreyObject", nearest.gameObject);
        }
        else
        {
            fsm.blackboard.Set("PreyDetected", false);
        }
    }

    //public override void CheckTransitions(StateMachine fsm)
    //{
        //if (fsm.blackboard.Get<bool>("PreyDetected"))
        //{
            //GameObject preyObj = fsm.blackboard.Get<GameObject>("PreyObject");
            //if (preyObj != null)
            //{
              //    }
      //  }
    //}

    public override void ExitState(StateMachine fsm)
    {
        Debug.Log($"{fsm.name} → Sale de SearchPreyState");
    }

    private void PickNewDestination(StateMachine fsm, NavMeshAgent agent)
    {
        Vector3 randomDir = Random.insideUnitSphere * 15f;
        randomDir += fsm.transform.position;

        if (NavMesh.SamplePosition(randomDir, out NavMeshHit hit, 15f, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }
}
