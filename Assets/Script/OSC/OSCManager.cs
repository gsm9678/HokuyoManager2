using System.Collections.Generic;
using UnityEngine;

public class OSCManager : MonoBehaviour
{
    public static OSCManager instance;
    [SerializeField] OscOut OSC_ChannelPrefab;
    readonly List<OscOut> channels = new List<OscOut>();
    readonly OscMessage message = new OscMessage();
    string start, data, end, quit;

    void Start()
    {
        instance = this;
        SetPrefix();
        for (int i = 0; i < GameManager.instance.data.OSCSettings.Count; i++)
            Change("OSCAdd", i);
        GameManager.instance.OSCManageAction += Change;
    }

    void SetPrefix()
    {
        string prefix = "/" + GameManager.instance.data.OSC_Message_Address;
        start = prefix + "/Start";
        data = prefix + "/Data";
        end = prefix + "/End";
        quit = prefix + "/Quit";
    }

    void Change(string name, int index)
    {
        if (name == "OSC_Message_Address") { SetPrefix(); return; }
        if (name == "OSCAdd")
        {
            index = channels.Count;
            channels.Add(Instantiate(OSC_ChannelPrefab, transform));
        }
        if (index < 0 || index >= channels.Count) return;
        var channel = channels[index];
        switch (name)
        {
            case "OSCRemove":
                channel.Close();
                channels.RemoveAt(index);
                Destroy(channel.gameObject);
                return;
            case "Disconnect_OSC": channel.Close(); return;
            case "OSC_IP_Address":
            case "OSC_Port":
                if (!channel.isOpen) return;
                break;
            case "OSCAdd":
            case "Connect_OSC": break;
            default: return;
        }
        var target = GameManager.instance.data.OSCSettings[index];
        channel.Close();
        if (!channel.Open(target.OSC_Port, target.OSC_IP_Address))
            Debug.LogWarning("Could not open OSC output " + index);
    }

    void Send(string address, Vector2? xy = null)
    {
        message.Clear();
        message.address = address;
        if (xy.HasValue)
        {
            message.Add(xy.Value.x);
            message.Add(xy.Value.y);
        }
        else message.Add(1);
        message.Add("");
        foreach (var channel in channels)
            if (channel && channel.isOpen) channel.Send(message);
    }

    public void StartMessage(Vector2 size) => Send(start, size);
    public void SensorMessage(Vector2 center) => Send(data, center);
    public void EndMessage() => Send(end);
    void OnApplicationQuit()
    {
        Send(quit);
        foreach (var channel in channels)
            if (channel && channel.isOpen) channel.SendAutoBundle();
    }

    void OnDestroy()
    {
        if (GameManager.instance) GameManager.instance.OSCManageAction -= Change;
        if (instance == this) instance = null;
    }
}
