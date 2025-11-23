using UnityEngine;
using System.Collections.Generic;


public class WaypointManager : MonoBehaviour
{
    [SerializeField]
    private List<WayPoint> waypoints = new List<WayPoint>();


    static private WaypointManager instance = null;
    static public WaypointManager Instance { get {  return instance; } }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    public WayPoint GetWayPoint(int index)
    {
        if(index < waypoints.Count)
        {
            return waypoints[index];
        }
        return null;
    }

    public WayPoint GetRandomWayPoint()
    {
        if(waypoints.Count == 0)
        {
            return null;
        }
        int randomIndex = Random.Range(0, waypoints.Count);
        return waypoints[randomIndex];
    }

    public WayPoint GetClosesrWayPoint(Vector3 position)
    {
        if(waypoints.Count == 0)
        {
            return null;
        }
        
        WayPoint closestWaypoint = null;
        float closestDistanceSq = float.MaxValue;
        foreach(WayPoint waypoint in waypoints)
        {
            float distSq = Vector3.SqrMagnitude(waypoint.transform.position - position);
            if (distSq < closestDistanceSq)
            {
                closestDistanceSq = distSq;
                closestWaypoint = waypoint;
            }
        }
        return closestWaypoint;
    }

    public WayPoint GetRandomWaypointInRange(Vector3 position, float range)
    {
        float distSq = range * range;
        List<WayPoint> intRangeWaypoints = new List<WayPoint>();

        foreach(WayPoint waypoint in waypoints)
        {
            if(Vector3.SqrMagnitude(waypoint.transform.position - position) < distSq)
            {
                intRangeWaypoints.Add(waypoint);
            }
        }

        if (intRangeWaypoints.Count == 0)
        {
            return null;
        }

        int randomIndex = Random.Range(0, intRangeWaypoints.Count);
        return intRangeWaypoints[randomIndex];

    }
}
