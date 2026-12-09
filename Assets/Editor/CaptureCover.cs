using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Renders the first tour waypoint to a 630x500 PNG (itch.io recommended cover size).
// Run with the graphics device (do NOT use -nographics).
public static class CaptureCover
{
    const string ScenePath = "Assets/Scenes/CasaDePedra.unity";
    const string OutPath = "/Users/armandohector/repos/realidadevirtual/unity_prep/cover_itchio_630x500.png";

    public static void Run()
    {
        EditorSceneManager.OpenScene(ScenePath);
        var cam = Camera.main;
        var pos = GameObject.Find("WP_1_Vista_geral");
        var look = GameObject.Find("WP_1_Vista_geral_alvo");
        if (cam == null || pos == null || look == null)
        {
            Debug.LogError("CASA_COVER_MISSING");
            EditorApplication.Exit(1);
            return;
        }

        cam.transform.position = pos.transform.position;
        cam.transform.LookAt(look.transform.position);

        int w = 630, h = 500;
        var rt = new RenderTexture(w, h, 24);
        var prev = cam.targetTexture;
        cam.targetTexture = rt;
        cam.Render();

        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();
        File.WriteAllBytes(OutPath, tex.EncodeToPNG());

        cam.targetTexture = prev;
        RenderTexture.active = null;
        Object.DestroyImmediate(tex);
        rt.Release();

        Debug.Log("CASA_COVER_OK " + OutPath);
        EditorApplication.Exit(0);
    }
}
