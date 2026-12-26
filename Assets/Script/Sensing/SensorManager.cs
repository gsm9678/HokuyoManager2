using HKY;
using System.Collections.Generic;
using UnityEngine;

public class SensorManager : MonoBehaviour
{
    [SerializeField] Transform tr_SensorData_Busket;
    [SerializeField] GameObject p_SensorData;
    readonly List<URGSensorObjectDetector> devices = new List<URGSensorObjectDetector>();
    readonly List<string> sources = new List<string>();
    readonly List<Vector3> samples = new List<Vector3>();
    List<SensorSettingModel> settings;
    public bool HasDemo => sources.Exists(VirtualLidar.IsVirtual);

    void Start()
    {
        settings = GameManager.instance.data.SensorSettingModels;
        for (int i = 0; i < settings.Count; i++)
        {
            Add();
            Connect(i);
        }
        GameManager.instance.SensorManageAction += Changed;
    }

    void Add()
    {
        devices.Add(null);
        sources.Add(null);
    }

    void Changed(string name, int i)
    {
        if (name == "SensorAdd") { Add(); return; }
        if (i < 0 || i >= sources.Count) return;
        switch (name)
        {
            case "SensorRemove":
                Disconnect(i);
                devices.RemoveAt(i);
                sources.RemoveAt(i);
                break;
            case "SensorConnect": Connect(i); break;
            case "Hokuyo_IP_Address":
            case "SensorDisconnect": Disconnect(i); break;
        }
    }

    void Connect(int i)
    {
        Disconnect(i);
        string source = settings[i].Hokuyo_IP_Address;
        if (!VirtualLidar.ValidSource(source)) return;
        sources[i] = source;
        if (VirtualLidar.IsVirtual(source)) return;
        var device = Instantiate(p_SensorData, tr_SensorData_Busket).GetComponent<URGSensorObjectDetector>();
        device.ip_address = source;
        devices[i] = device;
        device.gameObject.SetActive(true);
    }

    void Disconnect(int i)
    {
        sources[i] = null;
        var device = devices[i];
        if (!device) return;
        device.DisableTCP();
        device.gameObject.SetActive(false);
        Destroy(device.gameObject);
        devices[i] = null;
    }

    public List<Vector3> Read(int i, Vector2? pointer, bool noise)
    {
        if (VirtualLidar.IsVirtual(sources[i]))
        {
            VirtualLidar.Scan(sources[i], Time.time, pointer, noise, samples);
            return samples;
        }
        return devices[i] && devices[i].HasFreshScan ? devices[i].DirectedDistances : null;
    }

    void OnDestroy()
    {
        if (GameManager.instance) GameManager.instance.SensorManageAction -= Changed;
    }
}
