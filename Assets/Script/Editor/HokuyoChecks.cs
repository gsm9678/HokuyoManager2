using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class HokuyoChecks
{
    [MenuItem("Tools/Hokuyo/Run regression checks")]
    public static void Run()
    {
        var db = new DBSCAN();
        var settings = new ScaleSizeDataModel { Epsilon = 1, Min_Point = 4 };
        var points = new[] { -1f, -1.7f, -1.8f, -1.9f, 0, 1, 1.7f, 1.8f, 1.9f }
            .Select(x => new DBSCANPoint { Position = new Vector2(x, 0) }).ToList();
        var centers = new List<Vector2>();
        foreach (int sign in new[] { -1, 1 })
        {
            if (db.Run(points, centers, settings) != 2 ||
                !Mathf.Approximately(centers[0].x, sign * 1.28f) ||
                !Mathf.Approximately(centers[1].x, -sign * 1.6f))
                throw new Exception("Shared border centroid mismatch");
            points.Reverse();
        }
        points.RemoveRange(1, points.Count - 1);
        if (db.Run(points, centers, settings) != 0 || centers.Count != 0 || points[0].ClusterId != -1)
            throw new Exception("Stale cluster");
        points.Clear();
        if (db.Run(points, centers, settings) != 0) throw new Exception("Empty input");
        var samples = new List<Vector3>();
        VirtualLidar.Scan(VirtualLidar.Left, 0, Vector2.zero, false, samples);
        if (samples.Count == 0 || DataManager.IsIp("127.0.0.256") || DataManager.IsPrefix(""))
            throw new Exception("Demo or settings check failed");
        Debug.Log("Hokuyo regression checks passed");
    }
}
