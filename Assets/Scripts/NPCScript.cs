using System.Collections.Generic;
using PathFinding.BehaviourTrees;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class NPCScript : MonoBehaviour
{
    [SerializeField] private List<Transform> waypoints = new();
    [SerializeField] private GameObject monaLisa;
    [SerializeField] private GameObject gem;
    [SerializeField] private GameObject van;
    [SerializeField] private Transform gemApproach;
    [SerializeField] private Transform paintingApproach;
    [SerializeField] private Transform vanApproach;

    private NavMeshAgent agent;
    private BehaviourTree tree;
    private PrioritySelector priorities;
    private Vector3 startPosition;
    private Quaternion startRotation;

    public bool AlarmActive { get; private set; }
    public bool Escaped { get; private set; }
    public string Loot { get; private set; }
    public string Branch => priorities?.ActiveBranch?.name;
    public Node.Status LastStatus { get; private set; } = Node.Status.Running;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        startPosition = transform.position;
        startRotation = transform.rotation;
        BuildTree();
    }

    private void Update() => LastStatus = tree.Process();

    private void BuildTree()
    {
        var shouldEscape = new Selector("¿Hay que escapar?");
        shouldEscape.AddChild(new Leaf("¿Tiene botín?", new Condition(() => Loot != null)));
        shouldEscape.AddChild(new Leaf("¿Alarma activa?", new Condition(() => AlarmActive)));

        var escape = new Sequence("Escapar", 100);
        escape.AddChild(shouldEscape);
        escape.AddChild(new Leaf("Ir a la furgoneta", new MoveToTarget(agent, vanApproach ? vanApproach : van.transform)));
        escape.AddChild(new Leaf("Salir del museo", new ActionStrategy(() => Escaped = true)));

        var steal = new Selector("Elegir pieza");
        steal.AddChild(Steal(gem, gemApproach, "Gema"));
        steal.AddChild(Steal(monaLisa, paintingApproach, "Mona Lisa"));

        priorities = new PrioritySelector("Ladrón");
        priorities.AddChild(escape);
        var keepGoingAfterStealing = new UntilFail("Robar", 50);
        keepGoingAfterStealing.AddChild(steal);
        priorities.AddChild(keepGoingAfterStealing);
        priorities.AddChild(new Leaf("Patrullar", new PatrolStrategy(agent, waypoints), 10));

        tree = new BehaviourTree("Museum Heist");
        tree.AddChild(priorities);
    }

    private Sequence Steal(GameObject valuable, Transform approach, string label)
    {
        bool Available() => valuable && valuable.activeInHierarchy;

        var sequence = new Sequence("Robar " + label);
        sequence.AddChild(new Leaf("¿Disponible?", new Condition(Available)));
        sequence.AddChild(new Leaf("Acercarse", new MoveToTarget(agent, approach ? approach : valuable.transform, Available)));
        sequence.AddChild(new Leaf("Recoger", new ActionStrategy(() =>
        {
            valuable.SetActive(false);
            Loot = label;
        })));
        return sequence;
    }

    public void RaiseAlarm() => AlarmActive = true;

    public void Restart(bool gemAvailable, bool paintingAvailable)
    {
        tree.Reset();
        if (agent.isOnNavMesh)
        {
            agent.ResetPath();
            agent.Warp(startPosition);
        }

        transform.rotation = startRotation;
        gem.SetActive(gemAvailable);
        monaLisa.SetActive(paintingAvailable);
        AlarmActive = false;
        Escaped = false;
        Loot = null;
        LastStatus = Node.Status.Running;
    }
}
