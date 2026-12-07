using UnityEngine;

// Camera tour between waypoints.
// - Buttons (bottom of screen) or Left/Right arrows (Space = next) move to the previous/next waypoint.
// - When idle, hold the left mouse button and drag to look around.
// Works with the legacy Input Manager (default in this project).
public class WaypointTour : MonoBehaviour
{
    [Tooltip("Pontos de câmera, em ordem de visita.")]
    public Transform[] waypoints;

    [Tooltip("Alvo para onde a câmera olha em cada ponto (mesmo tamanho de waypoints). Opcional.")]
    public Transform[] lookTargets;

    [Tooltip("Tempo do deslocamento entre dois pontos, em segundos.")]
    public float travelSeconds = 6f;

    [Tooltip("Sensibilidade do olhar livre com o mouse.")]
    public float lookSensitivity = 2f;

    int _index;
    bool _moving;
    float _t;
    Vector3 _fromPos, _toPos;
    Quaternion _fromRot, _toRot;
    float _yaw, _pitch;

    public int CurrentIndex => _index;

    void Start()
    {
        if (waypoints == null || waypoints.Length == 0)
        {
            enabled = false;
            return;
        }
        _index = 0;
        transform.position = waypoints[0].position;
        transform.rotation = RotationFor(0);
        SyncLookFromTransform();
    }

    void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.Space)) Go(_index + 1);
        if (Input.GetKeyDown(KeyCode.LeftArrow)) Go(_index - 1);

        if (_moving)
        {
            _t += Time.deltaTime / Mathf.Max(0.1f, travelSeconds);
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_t));
            transform.position = Vector3.Lerp(_fromPos, _toPos, k);
            transform.rotation = Quaternion.Slerp(_fromRot, _toRot, k);
            if (_t >= 1f)
            {
                _moving = false;
                SyncLookFromTransform();
            }
            return;
        }

        if (Input.GetMouseButton(0))
        {
            _yaw += Input.GetAxis("Mouse X") * lookSensitivity;
            _pitch = Mathf.Clamp(_pitch - Input.GetAxis("Mouse Y") * lookSensitivity, -80f, 80f);
            transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }
    }

    public void Go(int i)
    {
        if (waypoints == null || i < 0 || i >= waypoints.Length) return;
        if (_moving || i == _index) return;

        _fromPos = transform.position;
        _fromRot = transform.rotation;
        _toPos = waypoints[i].position;
        _toRot = RotationFor(i);
        _index = i;
        _t = 0f;
        _moving = true;
    }

    Quaternion RotationFor(int i)
    {
        Vector3 pos = waypoints[i].position;
        Vector3 target = (lookTargets != null && i < lookTargets.Length && lookTargets[i] != null)
            ? lookTargets[i].position
            : pos + waypoints[i].forward;
        Vector3 dir = target - pos;
        return dir.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(dir) : waypoints[i].rotation;
    }

    void SyncLookFromTransform()
    {
        Vector3 e = transform.eulerAngles;
        _pitch = e.x > 180f ? e.x - 360f : e.x;
        _yaw = e.y;
    }

    void OnGUI()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        float h = 44f;
        GUILayout.BeginArea(new Rect(10, Screen.height - h - 10, Screen.width - 20, h));
        GUILayout.BeginHorizontal();

        GUI.enabled = _index > 0 && !_moving;
        if (GUILayout.Button("« Anterior", GUILayout.Height(h))) Go(_index - 1);

        GUI.enabled = _index < waypoints.Length - 1 && !_moving;
        if (GUILayout.Button("Próximo »", GUILayout.Height(h))) Go(_index + 1);

        GUI.enabled = true;
        GUILayout.Label("  " + (_index + 1) + "/" + waypoints.Length + "  " + waypoints[_index].name);

        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }
}
