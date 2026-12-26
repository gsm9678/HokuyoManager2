using System;
using System.IO;
using System.Net;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class DataManager : MonoBehaviour
{
    string path;
    string status;
    float until;

    public static bool IsIp(string value) =>
        value != null && value.Split('.').Length == 4 &&
        IPAddress.TryParse(value, out var ip) && ip.ToString() == value;

    public static bool IsPrefix(string value) =>
        !string.IsNullOrWhiteSpace(value) && !value.StartsWith("/") && !value.EndsWith("/") &&
        !value.Contains("//") && !System.Text.RegularExpressions.Regex.IsMatch(value, @"[^A-Za-z0-9_./-]");

    static DataFormat Read(string file)
    {
        var d = JsonUtility.FromJson<DataFormat>(File.ReadAllText(file));
        if (d?.RoomSizeData == null || !(d.RoomSizeData.X_Size_Value > 0 && d.RoomSizeData.Y_Size_Value > 0)
            || d.ScaleSizeData == null || !(d.ScaleSizeData.Epsilon > 0 && d.ScaleSizeData.Min_Point >= 1)
            || !IsPrefix(d.OSC_Message_Address) || d.Max_SendSignal < 0
            || d.OSCSettings == null || d.OSCSettings.Exists(o => o == null || !IsIp(o.OSC_IP_Address) || o.OSC_Port < 1 || o.OSC_Port > 65535)
            || d.SensorSettingModels == null || d.SensorSettingModels.Exists(s => s == null || !VirtualLidar.ValidSource(s.Hokuyo_IP_Address))
            || d.NeglectAreas == null || d.NeglectAreas.Contains(null))
            throw new InvalidDataException("Invalid database.json");
        return d;
    }

    void Start()
    {
        path = Path.Combine(Application.dataPath, "database.json");
        try
        {
            GameManager.instance.data = File.Exists(path) ? Read(path) : VirtualLidar.Example();
        }
        catch (Exception e)
        {
            GameManager.instance.data = VirtualLidar.Example();
            Report("Load failed - using demo", e);
        }
    }

    public void JsonSave()
    {
        try
        {
            string temp = path + ".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(GameManager.instance.data, true));
            Read(temp);
            if (File.Exists(path)) File.Replace(temp, path, path + ".bak");
            else File.Move(temp, path);
            Report("Settings saved");
        }
        catch (Exception e) { Report("Save failed", e); }
    }

    void Report(string message, Exception error = null)
    {
        if (error != null) Debug.LogWarning(message + " / " + error.Message);
        status = message;
        until = Time.unscaledTime + 3;
    }

    void OnGUI()
    {
        if (Time.unscaledTime < until) GUI.Box(new Rect(Screen.width / 2 - 105, 36, 210, 26), status);
    }
}
