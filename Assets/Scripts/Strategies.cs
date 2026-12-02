using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace PathFinding.BehaviourTrees
{
    public interface IStrategy
    {
        Node.Status Process();
        void Reset() { }
    }

    public class ActionStrategy : IStrategy
    {
        private readonly Action action;

        public ActionStrategy(Action action)
        {
            this.action = action;
        }

        public Node.Status Process()
        {
            action();
            return Node.Status.Success;
        }
    }

    public class Condition : IStrategy
    {
        private readonly Func<bool> predicate;

        public Condition(Func<bool> predicate)
        {
            this.predicate = predicate;
        }

        public Node.Status Process() => predicate() ? Node.Status.Success : Node.Status.Failure;
    }

    public class PatrolStrategy : IStrategy
    {
        private readonly List<MoveToTarget> route = new();
        private int currentPoint;

        public PatrolStrategy(NavMeshAgent agent, IEnumerable<Transform> waypoints)
        {
            foreach (Transform waypoint in waypoints)
                route.Add(new MoveToTarget(agent, waypoint));
        }

        public Node.Status Process()
        {
            if (route.Count == 0)
                return Node.Status.Failure;

            MoveToTarget leg = route[currentPoint];
            if (leg.Process() != Node.Status.Running)
            {
                leg.Reset();
                currentPoint = (currentPoint + 1) % route.Count;
            }

            return Node.Status.Running;
        }

        public void Reset()
        {
            foreach (MoveToTarget leg in route)
                leg.Reset();

            currentPoint = 0;
        }
    }

    public class MoveToTarget : IStrategy
    {
        private readonly NavMeshAgent agent;
        private readonly Transform target;
        private readonly Func<bool> isAvailable;
        private bool moving;

        public MoveToTarget(NavMeshAgent agent, Transform target, Func<bool> isAvailable = null)
        {
            this.agent = agent;
            this.target = target;
            this.isAvailable = isAvailable;
        }

        public Node.Status Process()
        {
            if (!agent.isOnNavMesh || target == null || isAvailable?.Invoke() == false)
                return Node.Status.Failure;

            if (!moving)
            {
                var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
                if (!NavMesh.SamplePosition(target.position, out NavMeshHit hit, 2f, filter))
                    return Node.Status.Failure;

                moving = agent.SetDestination(hit.position);
                return moving ? Node.Status.Running : Node.Status.Failure;
            }

            if (agent.pathPending)
                return Node.Status.Running;

            if (agent.pathStatus != NavMeshPathStatus.PathComplete)
                return Node.Status.Failure;

            return agent.remainingDistance <= Mathf.Max(agent.stoppingDistance, 0.18f)
                ? Node.Status.Success : Node.Status.Running;
        }

        public void Reset() => moving = false;
    }
}
