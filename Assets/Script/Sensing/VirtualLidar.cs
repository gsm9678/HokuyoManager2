using System.Collections.Generic;
using UnityEngine;

// Two fixed mounts. Calibration belongs to the common processing path.
public static class VirtualLidar
{
    public const string Left = "demo-left", Right = "demo-right";
    public static bool IsVirtual(string s) => s == Left || s == Right;
    public static bool ValidSource(string s) => IsVirtual(s) || DataManager.IsIp(s);

    public static DataFormat Example() => new DataFormat
    {
        RoomSizeData = new RoomSizeDataModel { X_Size_Value = 720, Y_Size_Value = 420 },
        ScaleSizeData = new ScaleSizeDataModel { Epsilon = 15, Min_Point = 4 },
        OSCSettings = { new OSCSettingModel() },
        OSC_Message_Address = "Down", Max_SendSignal = 30,
        SensorSettingModels = {
            new SensorSettingModel { Hokuyo_IP_Address = Left, X_Position = -350, Zoom_IN_OUT = 10 },
            new SensorSettingModel { Hokuyo_IP_Address = Right, X_Position = 350, Rotate_Camera_Value = 180, Zoom_IN_OUT = 10 }
        }
    };

    public static void Scan(string source, float t, Vector2? pointer, bool noise, List<Vector3> samples)
    {
        samples.Clear();
        float side = source == Left ? 1 : -1;
        Visitor(pointer ?? new Vector2(265 * Mathf.Sin(t * .52f), 95 * Mathf.Cos(t * .84f)));
        Visitor(new Vector2(221 * Mathf.Cos(t * .39f), 130 * Mathf.Sin(t * .66f)));
        Visitor(new Vector2(159 * Mathf.Sin(t * .62f + 2), -112 + 41 * Mathf.Sin(t)));
        if (noise)
            for (int i = 0; i < 10; i++)
                samples.Add(new Vector3(1750 * Mathf.Sin(i * 71 + t), 2300 + 2010 * Mathf.Cos(i * 39 + t * .8f)));

        void Visitor(Vector2 p)
        {
            // Map to the scanner's local millimetres, then sample its visible surface.
            Vector2 local = new Vector2(-side * p.y, 350 + side * p.x) * 10;
            if (local.y <= 0 || local.sqrMagnitude > 4900 * 4900) return;
            float angle = Mathf.Atan2(-local.y, -local.x);
            for (int i = -6; i <= 6; i++)
            {
                float a = angle + i * .22f;
                float radius = 85 + (noise ? 13 * Mathf.Sin(i * 27 + t * 18 + side) : 0);
                samples.Add(local + radius * new Vector2(Mathf.Cos(a), Mathf.Sin(a)));
            }
        }
    }
}
