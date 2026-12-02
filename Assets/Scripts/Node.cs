using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace PathFinding.BehaviourTrees
{
    public class Node
    {
        public enum Status { Success, Failure, Running }

        public readonly string name;
        public readonly int priority;
        public readonly List<Node> children = new();
        protected int currentChild;

        public Node(string name = "Node", int priority = 0)
        {
            this.name = name;
            this.priority = priority;
        }

        public virtual void AddChild(Node child) => children.Add(child);

        public virtual Status Process() => children[currentChild].Process();

        public virtual void Reset()
        {
            currentChild = 0;
            foreach (Node child in children)
                child.Reset();
        }
    }

    public class Selector : Node
    {
        public Selector(string name, int priority = 0) : base(name, priority) { }

        public override Status Process()
        {
            while (currentChild < children.Count)
            {
                Status status = children[currentChild].Process();
                if (status == Status.Running)
                    return status;
                if (status == Status.Success)
                {
                    Reset();
                    return status;
                }

                currentChild++;
            }

            Reset();
            return Status.Failure;
        }
    }

    public class Sequence : Node
    {
        public Sequence(string name, int priority = 0) : base(name, priority) { }

        public override Status Process()
        {
            while (currentChild < children.Count)
            {
                Status status = children[currentChild].Process();
                if (status == Status.Running)
                    return status;
                if (status == Status.Failure)
                {
                    Reset();
                    return status;
                }

                currentChild++;
            }

            Reset();
            return Status.Success;
        }
    }

    public class PrioritySelector : Selector
    {
        private List<Node> orderedChildren;
        public Node ActiveBranch { get; private set; }

        public PrioritySelector(string name, int priority = 0) : base(name, priority) { }

        public override void AddChild(Node child)
        {
            base.AddChild(child);
            orderedChildren = null;
        }

        public override Status Process()
        {
            orderedChildren ??= children.OrderByDescending(child => child.priority).ToList();
            foreach (Node child in orderedChildren)
            {
                Status status = child.Process();
                if (status == Status.Failure)
                    continue;

                if (ActiveBranch != child)
                    ActiveBranch?.Reset();

                ActiveBranch = status == Status.Running ? child : null;
                return status;
            }

            ActiveBranch = null;
            return Status.Failure;
        }

        public override void Reset()
        {
            base.Reset();
            ActiveBranch = null;
        }
    }

    public class Leaf : Node
    {
        private readonly IStrategy strategy;

        public Leaf(string name, IStrategy strategy, int priority = 0) : base(name, priority)
        {
            this.strategy = strategy;
        }

        public override Status Process() => strategy.Process();

        public override void Reset() => strategy.Reset();
    }

    public class BehaviourTree : Node
    {
        public BehaviourTree(string name) : base(name) { }

        public override Status Process()
        {
            while (currentChild < children.Count)
            {
                Status status = children[currentChild].Process();
                if (status != Status.Success)
                    return status;

                currentChild++;
            }

            return Status.Success;
        }

        public void PrintTree()
        {
            var text = new StringBuilder();
            PrintNode(this, 0, text);
            Debug.Log(text.ToString());
        }

        private static void PrintNode(Node node, int indentLevel, StringBuilder text)
        {
            text.Append(' ', indentLevel * 2).AppendLine(node.name);
            foreach (Node child in node.children)
                PrintNode(child, indentLevel + 1, text);
        }
    }

    public class UntilFail : Node
    {
        public UntilFail(string name, int priority = 0) : base(name, priority) { }

        public override Status Process()
        {
            if (children[0].Process() != Status.Failure)
                return Status.Running;

            Reset();
            return Status.Failure;
        }
    }

    public class Inverter : Node
    {
        public Inverter(string name) : base(name) { }

        public override Status Process()
        {
            return children[0].Process() switch
            {
                Status.Running => Status.Running,
                Status.Failure => Status.Success,
                _ => Status.Failure
            };
        }
    }
}
