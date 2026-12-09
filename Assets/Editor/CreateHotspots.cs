using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Creates the info hotspots (icons + panels) in the Casa de Pedra scene.
// Anchor positions are fractions of the model's bounds, so adjust them in the Scene view if needed.
// Texts are placeholders in [colchetes] and must be checked with the research team before use.
public static class CreateHotspots
{
    const string ScenePath = "Assets/Scenes/CasaDePedra.unity";

    // name, anchor (fraction of size relative to center), title, body, video file (optional)
    static readonly (string name, Vector3 pos, string title, string body, string video)[] Defs =
    {
        ("Hot_1_Portico", new Vector3(-0.15f, 0.25f, -0.10f),
            "Pórtico da Casa de Pedra",
            "A Casa de Pedra é a entrada de uma caverna no PETAR (Parque Estadual Turístico do Alto Ribeira), no Vale do Ribeira, em São Paulo. O pórtico é apontado como uma das maiores bocas de caverna do Brasil.",
            ""),
        ("Hot_2_Hidrologia", new Vector3(0.10f, -0.05f, -0.05f),
            "Monitoramento hidrológico",
            "O projeto estuda como a água se movimenta dentro da caverna, para embasar um plano de abertura à visitação com segurança.",
            ""),
        ("Hot_3_Geologia", new Vector3(0.25f, 0.00f, 0.00f),
            "Contexto geológico",
            "A região é formada por rochas calcárias, que a água dissolve lentamente. Ao longo de muito tempo, esse processo criou cavernas e grandes aberturas como esta.",
            ""),
        ("Hot_4_LIDAR", new Vector3(-0.25f, 0.15f, 0.10f),
            "Levantamento por drone (LIDAR)",
            "O modelo 3D foi construído a partir de uma nuvem de pontos obtida com LIDAR embarcado em drone, que mede distâncias com alta precisão.",
            ""),
        ("Hot_5_Video", new Vector3(0.00f, 0.35f, -0.20f),
            "Vídeo: pesquisa hidrológica",
            "Vídeo explicativo sobre a pesquisa hidrológica da Casa de Pedra.",
            "pesquisa_hidrologica.mp4"),
    };

    [MenuItem("Tools/Casa de Pedra/Criar hotspots")]
    public static void Menu()
    {
        Create();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
    }

    // Batch entry point: opens the scene, creates hotspots, saves, exits.
    public static void Batch()
    {
        EditorSceneManager.OpenScene(ScenePath);
        Create();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        bool saved = EditorSceneManager.SaveOpenScenes();
        Debug.Log("CASA_HOT_DONE saved=" + saved);
        EditorApplication.Exit(0);
    }

    static void Create()
    {
        var model = GameObject.Find("CasaDePedra");
        var cam = Camera.main;
        if (model == null || cam == null)
        {
            Debug.LogError("CASA_HOT_MISSING model or camera");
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

        var old = GameObject.Find("Hotspots");
        if (old != null) Object.DestroyImmediate(old);
        var root = new GameObject("Hotspots").transform;

        var data = new HotspotData[Defs.Length];
        for (int i = 0; i < Defs.Length; i++)
        {
            var d = Defs[i];
            var anchor = new GameObject(d.name).transform;
            anchor.SetParent(root);
            anchor.position = c + Vector3.Scale(d.pos, s);

            data[i] = new HotspotData
            {
                title = d.title,
                body = d.body,
                videoFile = d.video,
                anchor = anchor
            };
        }

        var ui = cam.GetComponent<HotspotUI>();
        if (ui == null) ui = cam.gameObject.AddComponent<HotspotUI>();
        ui.hotspots = data;

        Debug.Log("CASA_HOT_CREATED " + data.Length);
    }
}
