using System.Collections.Generic;
using UnityEngine;

public sealed class DBSCAN
{
    readonly List<DBSCANPoint> neighbors = new List<DBSCANPoint>();
    readonly List<DBSCANPoint> frontier = new List<DBSCANPoint>();
    readonly Dictionary<Vector2Int, int> heads = new Dictionary<Vector2Int, int>();
    readonly List<int> next = new List<int>();
    float radius;

    public int Run(List<DBSCANPoint> points, List<Vector2> centers, ScaleSizeDataModel settings)
    {
        centers.Clear();
        heads.Clear();
        next.Clear();
        radius = Mathf.Max(0.0001f, settings.Epsilon);
        int minimum = Mathf.Max(1, Mathf.CeilToInt(settings.Min_Point));
        for (int i = 0; i < points.Count; i++)
        {
            var p = points[i];
            p.Visited = false;
            p.ClusterId = -1;
            var cell = Vector2Int.FloorToInt(p.Position / radius);
            next.Add(heads.TryGetValue(cell, out int head) ? head : -1);
            heads[cell] = i;
        }

        foreach (var seed in points)
        {
            if (seed.Visited) continue;
            frontier.Clear();
            Expand(points, seed, centers.Count, minimum);
            if (frontier.Count == 0) continue;

            Vector2 sum = Vector2.zero;
            for (int i = 0; i < frontier.Count; i++)
            {
                var member = frontier[i];
                sum += member.Position;
                if (!member.Visited) Expand(points, member, centers.Count, minimum);
            }
            centers.Add(sum / frontier.Count);
        }
        return centers.Count;
    }

    void Expand(List<DBSCANPoint> points, DBSCANPoint center, int id, int minimum)
    {
        center.Visited = true;
        neighbors.Clear();
        var cell = Vector2Int.FloorToInt(center.Position / radius);
        for (int x = -1; x <= 1; x++)
        for (int y = -1; y <= 1; y++)
        {
            if (!heads.TryGetValue(cell + new Vector2Int(x, y), out int i)) continue;
            for (; i >= 0; i = next[i])
                if ((points[i].Position - center.Position).sqrMagnitude <= radius * radius)
                    neighbors.Add(points[i]);
        }
        if (neighbors.Count < minimum) return;

        // A shared border point counts toward density but belongs to only one centroid.
        foreach (var p in neighbors)
        {
            if (p.ClusterId >= 0) continue;
            p.ClusterId = id;
            frontier.Add(p);
        }
    }
}
