using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Creates the camera waypoints for the Casa de Pedra scene.
// Positions are fractions of the model's bounds (size) relative to its center,
// so they are estimates: adjust them in the Scene view if a view looks wrong.
public static class CreateWaypoints
{
    const string ScenePath = "Assets/Scenes/CasaDePedra.unity";

    // name, camera position (fraction of size), look-at point (fraction of size)
    static readonly (string name, Vector3 pos, Vector3 look)[] Defs =
    {
        ("WP_1_Vista_geral",        new Vector3( 0.00f,  0.20f, -0.90f), new Vector3( 0.00f,  0.00f,  0.00f)),
        ("WP_2_Entrada_do_portico", new Vector3(-0.55f,  0.05f, -0.75f), new Vector3( 0.00f, -0.05f,  0.00f)),
        ("WP_3_Interior",           new Vector3( 0.05f, -0.05f, -0.55f), new Vector3( 0.00f,  0.05f,  0.15f)),
        ("WP_4_Sobrevoo_lateral",   new Vector3( 0.70f,  0.25f, -0.20f), new Vector3( 0.00f,  0.00f,  0.00f)),
        ("WP_5_Topo",               new Vector3( 0.00f,  0.60f, -1.05f), new Vector3( 0.00f, -0.05f,  0.00f)),
    };

    [MenuItem("Tools/Casa de Pedra/Criar waypoints")]
    public static void Menu()
    {
        Create();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
    }

    // Batch entry point: opens the scene, creates waypoints, saves, exits.
    public static void Batch()
    {
        EditorSceneManager.OpenScene(ScenePath);
        Create();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        bool saved = EditorSceneManager.SaveOpenScenes();
        Debug.Log("CASA_WP_DONE saved=" + saved);
        EditorApplication.Exit(0);
    }

    static void Create()
    {
        var model = GameObject.Find("CasaDePedra");
        var cam = Camera.main;
        if (model == null || cam == null)
        {
            Debug.LogError("CASA_WP_MISSING model or camera");
            return;
        }

        var bounds = new Bounds();
        bool first = true;
        foreach (var r in model.GetComponentsInChildren<Renderer>())
        {
            if (first) { bounds = r.bounds; first = false; }
            else bounds.Encapsulate(r.bounds);
        }
        Vector3 c = bounds.center;
        Vector3 s = bounds.size;

        var old = GameObject.Find("Waypoints");
        if (old != null) Object.DestroyImmediate(old);
        var root = new GameObject("Waypoints");
        var pointsRoot = new GameObject("Pontos").transform;
        var targetsRoot = new GameObject("Alvos").transform;
        pointsRoot.SetParent(root.transform);
        targetsRoot.SetParent(root.transform);

        var points = new Transform[Defs.Length];
        var targets = new Transform[Defs.Length];
        for (int i = 0; i < Defs.Length; i++)
        {
            var d = Defs[i];
            var p = new GameObject(d.name).transform;
            p.SetParent(pointsRoot);
            p.position = c + Vector3.Scale(d.pos, s);

            var t = new GameObject(d.name + "_alvo").transform;
            t.SetParent(targetsRoot);
            t.position = c + Vector3.Scale(d.look, s);

            points[i] = p;
            targets[i] = t;
        }

        var tour = cam.GetComponent<WaypointTour>();
        if (tour == null) tour = cam.gameObject.AddComponent<WaypointTour>();
        tour.waypoints = points;
        tour.lookTargets = targets;
        tour.travelSeconds = 6f;

        Debug.Log("CASA_WP_CREATED " + points.Length + " size=" + s);
    }
}
