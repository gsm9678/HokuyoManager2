using System.Collections.Generic;
using UnityEngine;

public class SensorPointUpdater : MonoBehaviour
{
    [SerializeField] SensorManager sensorManager;
    readonly ClusterManager clusters = new ClusterManager();
    readonly List<Vector2> positions = new List<Vector2>();
    RectTransform map;
    Camera canvasCamera;
    bool noise = true;

    void Start()
    {
        map = GameObject.Find("Map").GetComponent<RectTransform>();
        var canvas = map.GetComponentInParent<Canvas>();
        canvasCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
    }

    void Update()
    {
        var data = GameManager.instance.data;
        Vector2? pointer = null;
        if (sensorManager.HasDemo)
        {
            if (Input.GetKeyDown(KeyCode.F2)) noise = !noise;
            if (Input.GetMouseButton(0) && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                map, Input.mousePosition, canvasCamera, out var local) && map.rect.Contains(local))
                pointer = local - map.rect.center;
        }

        positions.Clear();
        for (int i = 0; i < data.SensorSettingModels.Count; i++)
        {
            var scan = sensorManager.Read(i, pointer, noise);
            if (scan == null) continue;
            var s = data.SensorSettingModels[i];
            var offset = new Vector2(s.X_Position, s.Y_Position);
            float angle = Mathf.Deg2Rad * s.Rotate_Camera_Value;
            float c = Mathf.Cos(angle), sin = Mathf.Sin(angle);
            float scale = s.Zoom_IN_OUT * .01f;
            foreach (var raw in scan)
            {
                if (raw.x == 0 && raw.y == 0) continue;
                // At zero degrees scanner (x,y) maps to room (y,-x).
                float x = s.Y_Flip ? -raw.y : raw.y;
                float y = s.X_Flip ? raw.x : -raw.x;
                var p = offset + scale * new Vector2(c*x - sin*y, sin*x + c*y);
                if (Visible(p, data)) positions.Add(p);
            }
        }
        clusters.StartCluster(positions);
    }

    static bool Visible(Vector2 p, DataFormat data)
    {
        if (Mathf.Abs(p.x) >= data.RoomSizeData.X_Size_Value / 2 ||
            Mathf.Abs(p.y) >= data.RoomSizeData.Y_Size_Value / 2) return false;
        foreach (var area in data.NeglectAreas)
            if (Mathf.Abs(p.x - area.X_Position_Value) < area.X_Size_Value / 2 &&
                Mathf.Abs(p.y - area.Y_Position_Value) < area.Y_Size_Value / 2) return false;
        return true;
    }

    readonly Vector3[] corners = new Vector3[4];
    GUIStyle title, caption;
    int lastPoints = -1, lastClusters = -1;
    string counts;

    void OnGUI()
    {
        if (!sensorManager.HasDemo || Event.current.type != EventType.Repaint) return;
        if (title == null)
        {
            title = new GUIStyle(GUI.skin.label) { fontSize = 21, fontStyle = FontStyle.Bold };
            caption = new GUIStyle(GUI.skin.label) { fontSize = 15, alignment = TextAnchor.MiddleRight };
        }
        map.GetWorldCorners(corners);
        var a = RectTransformUtility.WorldToScreenPoint(canvasCamera, corners[1]);
        var b = RectTransformUtility.WorldToScreenPoint(canvasCamera, corners[3]);
        float top = Screen.height - a.y;
        float bottom = Screen.height - b.y;
        float width = b.x - a.x;
        if (width < 530 || top < 48)
        {
            GUI.Box(new Rect(Screen.width / 2 - 150, 4, 300, 24),
                noise ? "Virtual LiDAR  |  Drag on map  |  F2 Noise ON" : "Virtual LiDAR  |  Drag on map  |  F2 Noise OFF");
            return;
        }
        var output = GameManager.instance.DBSCAN_output;
        if (lastPoints != output.points.Count || lastClusters != output.Centroids.Count)
        {
            lastPoints = output.points.Count;
            lastClusters = output.Centroids.Count;
            counts = $"{lastPoints} points     /     {lastClusters} clusters";
        }
        GUI.Label(new Rect(a.x, top - 40, 230, 34), "Virtual LiDAR", title);
        GUI.Label(new Rect(a.x, top - 39, width, 34), counts, caption);
        GUI.Label(new Rect(a.x, bottom + 6, width, 30),
            noise ? "Drag to move a visitor      |      F2   Noise ON" : "Drag to move a visitor      |      F2   Noise OFF", caption);
    }
}
