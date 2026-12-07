using UnityEngine;
using UnityEngine.Video;

[System.Serializable]
public class HotspotData
{
    public string title;

    [TextArea(3, 8)]
    public string body;

    [Tooltip("Arquivo em Assets/StreamingAssets/Videos (ex.: pesquisa_hidrologica.mp4). Deixe vazio se não houver vídeo.")]
    public string videoFile;

    [Tooltip("Ponto da cena onde o ícone aparece.")]
    public Transform anchor;
}

// Clickable info icons placed in the scene.
// Click an "i" icon -> a panel opens with title, text and (optional) video.
// Esc or the "Fechar" button closes the panel.
// Uses OnGUI, so it works in WebGL and on the Quest without extra UI setup.
[RequireComponent(typeof(Camera))]
public class HotspotUI : MonoBehaviour
{
    public HotspotData[] hotspots;

    VideoPlayer _player;
    RenderTexture _rt;
    Camera _cam;
    int _open = -1;

    GUIStyle _iconLabel;
    GUIStyle _titleStyle;
    GUIStyle _bodyStyle;

    void Start()
    {
        _cam = GetComponent<Camera>();

        _player = gameObject.AddComponent<VideoPlayer>();
        _player.playOnAwake = false;
        _player.isLooping = true;
        _player.renderMode = VideoRenderMode.RenderTexture;
        _rt = new RenderTexture(960, 540, 0);
        _player.targetTexture = _rt;
        _player.errorReceived += (vp, msg) => Debug.LogWarning("Video: " + msg);
    }

    void Update()
    {
        if (_open >= 0 && Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    void Open(int i)
    {
        _open = i;
        _player.Stop();
        var h = hotspots[i];
        if (!string.IsNullOrEmpty(h.videoFile))
        {
            _player.url = Application.streamingAssetsPath + "/Videos/" + h.videoFile;
            _player.Play();
        }
    }

    void Close()
    {
        _open = -1;
        _player.Stop();
    }

    void EnsureStyles()
    {
        if (_titleStyle != null) return;
        _iconLabel = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold, wordWrap = false };
        _iconLabel.normal.textColor = Color.white;
        _titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold, wordWrap = true };
        _bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true };
    }

    void OnGUI()
    {
        if (hotspots == null || _cam == null) return;
        EnsureStyles();

        // Icons
        for (int i = 0; i < hotspots.Length; i++)
        {
            var h = hotspots[i];
            if (h.anchor == null) continue;

            Vector3 sp = _cam.WorldToScreenPoint(h.anchor.position);
            if (sp.z <= 0f) continue; // behind the camera

            float x = sp.x;
            float y = Screen.height - sp.y;
            if (GUI.Button(new Rect(x - 18, y - 18, 36, 36), "i")) Open(i);
            GUI.Label(new Rect(x + 22, y - 11, 360, 24), h.title, _iconLabel);
        }

        // Panel
        if (_open < 0) return;
        var data = hotspots[_open];
        float w = Mathf.Min(460f, Screen.width * 0.42f);
        var panel = new Rect(Screen.width - w - 16f, 16f, w, Screen.height - 100f);
        GUI.Box(panel, GUIContent.none);

        GUILayout.BeginArea(new Rect(panel.x + 14, panel.y + 14, panel.width - 28, panel.height - 28));
        GUILayout.Label(data.title, _titleStyle);
        GUILayout.Space(8);

        if (!string.IsNullOrEmpty(data.videoFile))
        {
            float vh = (panel.width - 28f) * 9f / 16f;
            GUILayout.Box(_rt, GUILayout.Width(panel.width - 28f), GUILayout.Height(vh));
            GUILayout.Space(8);
        }

        GUILayout.Label(data.body, _bodyStyle);
        GUILayout.FlexibleSpace();

        if (GUILayout.Button("Fechar", GUILayout.Height(36))) Close();
        GUILayout.EndArea();
    }
}
