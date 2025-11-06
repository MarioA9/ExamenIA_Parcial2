using System;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;
using UnityEngine.AI;

namespace BehaviourTrees
{
    public interface IStrategy
    {
        Node.Status Process();
        void Reset();
    }

   public class Condition : IStrategy
    {
        readonly System.Func<bool> predicate;

        public Condition(System.Func<bool> predicate)
        {
            this.predicate = predicate;
        }

        public Node.Status Process() => predicate() ? Node.Status.Success : Node.Status.Failure;

        public void Reset()
        {
            // No necesita reiniciar nada, así que lo dejamos vacío.
        }
    }

    public class ActionStrategy : IStrategy
    {
        readonly System.Action doSomething;

        public ActionStrategy(System.Action doSomething)
        {
            this.doSomething = doSomething;
        }

        public Node.Status Process()
        {
            doSomething();
            return Node.Status.Success;
        }

        public void Reset()
        {
            // También sin implementación, evita el error
        }
    }

    public class PatrolStrategy : IStrategy
    {
        public Transform entity;
        public UnityEngine.AI.NavMeshAgent agent;
        public List<Transform> patrolPoints;
        public float patrolSpeed;
        public int currentIndex;

        private bool isPathCalculated;

        public PatrolStrategy(Transform entity, UnityEngine.AI.NavMeshAgent agent, List<Transform> patrolPoints, float patrolSpeed)
        {
            this.entity = entity;
            this.agent = agent;
            this.patrolPoints = patrolPoints;
            this.patrolSpeed = patrolSpeed;
        }

        public Node.Status Process()
        {
            if (currentIndex == patrolPoints.Count)
                return Node.Status.Success;

            var target = patrolPoints[currentIndex];
            agent.SetDestination(target.position);
            entity.LookAt(new Vector3(target.position.x, entity.position.y, target.position.z));

            if (isPathCalculated && agent.remainingDistance > 0.1f)
            {
                isPathCalculated = false;
                currentIndex++;
            }

            if (agent.pathPending)
                isPathCalculated = true;

            return Node.Status.Running;
        }

        public void Reset()
        {
            currentIndex = 0;
        }
    }
    
    
}


