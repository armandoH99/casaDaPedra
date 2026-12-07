using System.IO;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Batch setup for the Casa de Pedra scene. Run in two steps:
//   1) -executeMethod CasaDePedraSetup.AddURP   (installs URP package)
//   2) -executeMethod CasaDePedraSetup.Build    (imports model, URP asset, scene)
public static class CasaDePedraSetup
{
    const string SrcFbx = "/Users/armandohector/repos/realidadevirtual/unity_prep/CasaDePedra_250k.fbx";
    const string SrcTex = "/Users/armandohector/repos/realidadevirtual/unity_prep/CasaDePedra_4K.jpg";
    const string FbxAsset = "Assets/Models/CasaDePedra_250k.fbx";
    const string TexAsset = "Assets/Textures/CasaDePedra_4K.jpg";
    const string ScenePath = "Assets/Scenes/CasaDePedra.unity";

    static AddRequest _add;

    public static void AddURP()
    {
        _add = Client.Add("com.unity.render-pipelines.universal");
        EditorApplication.update += WaitAdd;
    }

    static void WaitAdd()
    {
        if (!_add.IsCompleted) return;
        EditorApplication.update -= WaitAdd;
        if (_add.Status == StatusCode.Success)
            Debug.Log("CASA_URP_OK " + _add.Result.version);
        else
            Debug.LogError("CASA_URP_FAIL " + _add.Error.message);
        EditorApplication.Exit(_add.Status == StatusCode.Success ? 0 : 1);
    }

    // Double-sided rock material, skybox instead of flat background
    public static void FixLook()
    {
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(FbxAsset))
        {
            var m = o as Material;
            if (m == null) continue;
            m.SetFloat("_Cull", 0f);            // Off = render both faces
            m.SetFloat("_DoubleSidedEnable", 1f);
            m.doubleSidedGI = true;
            EditorUtility.SetDirty(m);
        }
        AssetDatabase.SaveAssets();

        var scene = EditorSceneManager.OpenScene(ScenePath);
        var cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.Skybox;
        }
        var sky = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Skybox.mat");
        RenderSettings.skybox = sky;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("CASA_FIX_DONE sky=" + (sky != null));
        EditorApplication.Exit(0);
    }

    // WebGL test build into unity_prep/webgl_build
    public static void BuildWebGL()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
        var opts = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = "/Users/armandohector/repos/realidadevirtual/unity_prep/webgl_build",
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };
        var report = BuildPipeline.BuildPlayer(opts);
        Debug.Log("CASA_WEBGL_RESULT " + report.summary.result + " size=" + report.summary.totalSize);
        EditorApplication.Exit(report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
    }

    // Assigns the URP asset created by the menu item (it lands in Assets root)
    public static void AssignURP()
    {
        const string p = "Assets/New Universal Render Pipeline Asset.asset";
        var urp = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(p);
        if (urp == null) { Debug.LogError("CASA_URP_ASSET_MISSING"); EditorApplication.Exit(1); return; }
        GraphicsSettings.defaultRenderPipeline = urp;
        QualitySettings.renderPipeline = urp;
        AssetDatabase.SaveAssets();
        Debug.Log("CASA_URP_ASSIGNED " + p);
        EditorApplication.Exit(0);
    }

    public static void Build()
    {
        Directory.CreateDirectory("Assets/Models");
        Directory.CreateDirectory("Assets/Textures");
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Settings");
        File.Copy(SrcFbx, FbxAsset, true);
        File.Copy(SrcTex, TexAsset, true);
        AssetDatabase.Refresh();

        // Texture: 4K, compressed, mipmaps
        var texImp = (TextureImporter)AssetImporter.GetAtPath(TexAsset);
        texImp.maxTextureSize = 4096;
        texImp.textureCompression = TextureImporterCompression.Compressed;
        texImp.mipmapEnabled = true;
        texImp.SaveAndReimport();

        // Model: meters, keep materials
        var mi = (ModelImporter)AssetImporter.GetAtPath(FbxAsset);
        mi.globalScale = 1f;
        mi.useFileScale = true;
        mi.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
        mi.importBlendShapes = false;
        mi.importAnimation = false;
        mi.meshCompression = ModelImporterMeshCompression.Off;
        mi.isReadable = false;
        mi.SaveAndReimport();

        // URP asset (menu item creates asset + renderer data in the selected folder)
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<Object>("Assets/Settings");
        bool menuOk = EditorApplication.ExecuteMenuItem("Assets/Create/Rendering/URP Asset (with Universal Renderer)");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("CASA_URP_MENU " + menuOk);

        string[] guids = AssetDatabase.FindAssets("t:RenderPipelineAsset", new[] { "Assets/Settings" });
        if (guids.Length > 0)
        {
            var urp = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(AssetDatabase.GUIDToAssetPath(guids[0]));
            GraphicsSettings.defaultRenderPipeline = urp;
            QualitySettings.renderPipeline = urp;
            Debug.Log("CASA_URP_ASSET " + AssetDatabase.GUIDToAssetPath(guids[0]));
        }
        else
        {
            Debug.LogError("CASA_URP_ASSET_MISSING");
        }

        // Materials from the FBX -> URP/Lit, rock-like values
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(TexAsset);
        var litShader = Shader.Find("Universal Render Pipeline/Lit");
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(FbxAsset))
        {
            var m = o as Material;
            if (m == null) continue;
            m.shader = litShader;
            m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", Color.white);
            m.SetFloat("_Metallic", 0f);
            m.SetFloat("_Smoothness", 0.15f);
            EditorUtility.SetDirty(m);
            Debug.Log("CASA_MAT " + m.name);
        }
        AssetDatabase.SaveAssets();

        // Scene
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(FbxAsset);
        var model = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        model.name = "CasaDePedra";

        var bounds = new Bounds(Vector3.zero, Vector3.zero);
        bool first = true;
        foreach (var mf in model.GetComponentsInChildren<MeshFilter>())
        {
            var mc = mf.gameObject.AddComponent<MeshCollider>();
            mc.sharedMesh = mf.sharedMesh;
            var r = mf.GetComponent<Renderer>();
            if (r == null) continue;
            if (first) { bounds = r.bounds; first = false; }
            else bounds.Encapsulate(r.bounds);
        }
        Debug.Log("CASA_BOUNDS size=" + bounds.size + " center=" + bounds.center);

        // Sun-like directional light entering the cave mouth
        var light = Object.FindFirstObjectByType<Light>();
        if (light != null)
        {
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(35f, -30f, 0f);
            light.intensity = 1.2f;
            light.shadows = LightShadows.Soft;
        }

        // Exponential fog, humid greenish-grey
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.004f;
        RenderSettings.fogColor = new Color(0.55f, 0.62f, 0.6f);

        // Camera: look at the portal from in front
        var cam = Camera.main;
        if (cam != null)
        {
            float d = Mathf.Max(bounds.size.magnitude, 10f);
            cam.transform.position = bounds.center + new Vector3(0f, bounds.extents.y * 0.2f, -d * 0.6f);
            cam.transform.LookAt(bounds.center);
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = d * 4f;
        }

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("CASA_SETUP_DONE");
        EditorApplication.Exit(0);
    }
}
