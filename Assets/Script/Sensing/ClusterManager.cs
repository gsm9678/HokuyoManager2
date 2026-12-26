using System.Collections.Generic;
using UnityEngine;

public sealed class ClusterManager
{
    readonly DBSCAN algorithm = new DBSCAN();
    readonly List<DBSCANPoint> pool = new List<DBSCANPoint>();

    public void StartCluster(List<Vector2> positions)
    {
        var output = GameManager.instance.DBSCAN_output;
        output.points.Clear();
        for (int i = 0; i < positions.Count; i++)
        {
            if (i == pool.Count) pool.Add(new DBSCANPoint());
            pool[i].Position = positions[i];
            output.points.Add(pool[i]);
        }
        algorithm.Run(output.points, output.Centroids, GameManager.instance.data.ScaleSizeData);
    }
}
