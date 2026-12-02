using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class HeistDemo : MonoBehaviour
{
    [SerializeField] private NPCScript robber;
    private static readonly string[] Scenarios = { "Gema", "Mona Lisa", "Alarma en marcha", "Sin piezas" };
    private static readonly Color Ink = new(0.94f, 0.91f, 0.84f);
    private static readonly Color Gold = new(0.98f, 0.71f, 0.34f);
    private static readonly Color Panel = new(0.095f, 0.090f, 0.12f, 0.96f);

    private NavMeshAgent agent;
    private Camera view;
    private int scenario;
    private float movingSince = -1f;
    private GUIStyle title;
    private GUIStyle text;
    private GUIStyle button;

    private void Start()
    {
        agent = robber.GetComponent<NavMeshAgent>();
        view = Camera.main;
        SelectScenario(0);
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.digit1Key.wasPressedThisFrame) SelectScenario(0);
            if (keyboard.digit2Key.wasPressedThisFrame) SelectScenario(1);
            if (keyboard.digit3Key.wasPressedThisFrame) SelectScenario(2);
            if (keyboard.digit4Key.wasPressedThisFrame) SelectScenario(3);
            if (keyboard.rKey.wasPressedThisFrame) SelectScenario(scenario);
            if (keyboard.spaceKey.wasPressedThisFrame) robber.RaiseAlarm();
        }

        if (scenario == 2 && !robber.AlarmActive && robber.Branch == "Robar" && agent.velocity.sqrMagnitude > 0.4f)
        {
            if (movingSince < 0f)
                movingSince = Time.time;

            if (Time.time - movingSince >= 0.65f)
                robber.RaiseAlarm();
        }
    }

    public void SelectScenario(int index)
    {
        scenario = index;
        movingSince = -1f;
        robber.Restart(index == 0 || index == 2, index != 3);
    }

    private void OnGUI()
    {
        title ??= new GUIStyle(GUI.skin.label) { fontSize = 23, fontStyle = FontStyle.Bold };
        text ??= new GUIStyle(GUI.skin.label) { fontSize = 14 };
        button ??= new GUIStyle(text) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };

        Matrix4x4 oldMatrix = GUI.matrix;
        Color oldColor = GUI.color;
        float scale = Mathf.Min(Screen.width / 1024f, Screen.height / 576f);
        float width = Screen.width / scale;
        float height = Screen.height / scale;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        var header = new Rect(18, 18, 370, 74);
        Fill(header, Panel);
        Fill(new Rect(18, 18, 3, 74), Gold);
        Label(new Rect(31, 24, 330, 30), "MUSEUM HEIST", title, Ink);
        string activity = robber.Escaped ? "A salvo" : robber.Branch ?? "Decidiendo";
        Label(new Rect(32, 54, 343, 27), activity + "  ·  Botín: " + (robber.Loot ?? "—")
            + "  ·  Alarma: " + (robber.AlarmActive ? "ACTIVA" : "apagada"), text,
            robber.AlarmActive ? Gold : Ink);

        Vector3 labelPoint = view.WorldToScreenPoint(robber.transform.position + Vector3.up * 2.8f);
        if (labelPoint.z > 0f)
        {
            var marker = new Rect(labelPoint.x / scale - 31f, (Screen.height - labelPoint.y) / scale - 25f, 62f, 20f);
            Fill(marker, Panel);
            Label(marker, "Ladrón", button, Gold);
        }

        float barX = (width - 694f) / 2f;
        float barY = height - 61f;
        Fill(new Rect(barX, barY, 694f, 43f), Panel);
        for (int i = 0; i < Scenarios.Length; i++)
        {
            var cell = new Rect(barX + 6 + i * 122, barY + 6, 116, 31);
            bool selected = i == scenario;
            Fill(cell, selected ? Gold : new Color(0.23f, 0.20f, 0.26f));
            Label(cell, (i + 1) + "  " + Scenarios[i], button, selected ? Panel : Ink);
            if (GUI.Button(cell, GUIContent.none, GUIStyle.none))
                SelectScenario(i);
        }

        var alarm = new Rect(barX + 498, barY + 6, 108, 31);
        var reset = new Rect(barX + 608, barY + 6, 80, 31);
        Label(alarm, "Espacio  Alarma", button, Ink);
        Label(reset, "R  Reiniciar", button, Ink);
        if (GUI.Button(alarm, GUIContent.none, GUIStyle.none))
            robber.RaiseAlarm();
        if (GUI.Button(reset, GUIContent.none, GUIStyle.none))
            SelectScenario(scenario);

        GUI.color = oldColor;
        GUI.matrix = oldMatrix;
    }

    private static void Fill(Rect area, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(area, Texture2D.whiteTexture);
    }

    private static void Label(Rect area, string value, GUIStyle style, Color color)
    {
        GUI.color = color;
        GUI.Label(area, value, style);
    }
}
