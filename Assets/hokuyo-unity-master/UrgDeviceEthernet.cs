// Ethernet URG driver, based on Jun Fujimoto's get_distance_ethernet.cs.
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using SCIP_library;
using UnityEngine;

public class UrgDeviceEthernet : UrgDevice
{
    readonly object sync = new object();
    TcpClient active;
    bool connected;
    DateTime received;
    readonly List<long> latest = new List<long>(1081);

    public bool isConnected() { lock (sync) return connected; }

    public bool Fresh(float timeout)
    {
        lock (sync) return connected && latest.Count > 0 &&
            (DateTime.UtcNow - received).TotalSeconds <= timeout;
    }

    public void CopyTo(List<long> output)
    {
        lock (sync)
        {
            output.Clear();
            output.AddRange(latest);
        }
    }

    public void StartTCP(string ip, int port)
    {
        DeInit();
        var client = new TcpClient();
        lock (sync) active = client;
        new Thread(() => Receive(client, ip, port)) { IsBackground = true }.Start();
    }

    public void DeInit()
    {
        TcpClient old;
        lock (sync)
        {
            old = active;
            active = null;
            connected = false;
            latest.Clear();
        }
        old?.Close(); // Unblocks the worker. Only the current client can publish.
    }

    void OnDestroy() => DeInit();
    void OnApplicationQuit() => DeInit();

    void Receive(TcpClient client, string ip, int port)
    {
        try
        {
            var pending = client.BeginConnect(ip, port, null, null);
            using (var wait = pending.AsyncWaitHandle)
                if (!wait.WaitOne(1000)) return;
            client.EndConnect(pending);
            using (var stream = client.GetStream())
            using (var reader = new StreamReader(stream, Encoding.ASCII))
            {
                lock (sync)
                {
                    if (active != client) return;
                    connected = true;
                }
                WriteTo(stream, SCIP_Writer.MD(0, 1080, 1, 0, 0));
                var frame = new StringBuilder();
                var scan = new List<long>(1081);
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line.Length > 0)
                    {
                        frame.Append(line).Append('\n');
                        if (frame.Length > 65536) throw new InvalidDataException("Oversized scan");
                        continue;
                    }
                    string packet = frame.ToString();
                    frame.Clear();
                    if (!packet.StartsWith("MD")) continue;
                    long stamp = 0;
                    scan.Clear();
                    if (!SCIP_Reader.MD(packet, ref stamp, ref scan) || scan.Count != 1081) continue;
                    lock (sync)
                    {
                        if (active != client) return;
                        latest.Clear();
                        latest.AddRange(scan);
                        received = DateTime.UtcNow;
                    }
                }
            }
        }
        catch (Exception e)
        {
            lock (sync) if (active == client) Debug.LogWarning("URG: " + e.Message);
        }
        finally
        {
            lock (sync) if (active == client) connected = false;
            client.Close();
        }
    }

    static void WriteTo(NetworkStream stream, string command)
    {
        byte[] bytes = Encoding.ASCII.GetBytes(command);
        stream.Write(bytes, 0, bytes.Length);
    }

    public void Write(string command)
    {
        TcpClient client;
        lock (sync) client = connected ? active : null;
        if (client == null) return;
        try { WriteTo(client.GetStream(), command); }
        catch (Exception e) { Debug.LogWarning(e.Message); }
    }
}
