using System.Collections.Generic;
using BehaviourTrees;
using UnityEngine;
using UnityEngine.AI;

public class DekuScrub : MonoBehaviour
{
    public BehaviourTree dekuTree;
    private NavMeshAgent navMeshAgent;
    public List<Transform> patrolPoints = new List<Transform>();

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        dekuTree = new BehaviourTree("El Deku Tree");
        IStrategy patrolStrategy = new PatrolStrategy(transform, navMeshAgent, patrolPoints, 3f);
        dekuTree.AddChildren(new Leaf("Patrullano", patrolStrategy));
    }

    void Update()
    {
        dekuTree.Process();
    }
}
