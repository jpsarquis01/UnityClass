using System;
using UnityEngine;
using UnityEngine.AI;

public class AI_Agent : MonoBehaviour
{

    enum BehaviorState
    {
        Wonder,
        Seek
    }

    public class WonderData
    {
        public float minUpdateTime = 5.0f;
        public float maxUpdateTime = 15.0f;
        public float currentUpdateTime = 0.0f;
        public float moveRange = 30.0f;
        public Vector3 centerPoint = Vector3.zero;
        public Vector3 currentTarget = Vector3.zero;
    }

    public class SeekData
    { 
        public Vector3 lastTargetPosition = Vector3.zero;
        public float cantFindTime = 10.0f;
        public float currentCantFindTime = 0.0f;
    }

    [SerializeField]
    private GameObject objective = null;
    [SerializeField]
    private float viewDistance = 10.0f;
    private NavMeshAgent agent = null;
    BehaviorState behaviorState = BehaviorState.Wonder;
    private WonderData wonderData = new WonderData();
    private SeekData seekData = new SeekData();

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void SetDestination(Vector3 destination)
    {
        agent.SetDestination(destination);
    }

    private void Update()
    {
        switch(behaviorState)
        {
            case BehaviorState.Wonder:
                {
                    DoWonder();
                }
                break;
            case BehaviorState.Seek:
                {
                    DoSeek();
                }
                break;
                default:
                break;
        }
    }

    private void StartWonder()
    {
        //Vector2 radiusOffset = UnityEngine.Random.insideUnitCircle.normalized * wonderData.moveRange;
        //wonderData.currentTarget.x = wonderData.centerPoint.x + radiusOffset.x;
        //wonderData.currentTarget.z = wonderData.centerPoint.z + radiusOffset.y; // Inside unitCircle vector2
        //wonderData.currentTarget.y = wonderData.centerPoint.y;
        WayPoint waypoint = WaypointManager.Instance.GetRandomWayPoint();
        wonderData.currentTarget = waypoint.transform.position;
        wonderData.currentUpdateTime = UnityEngine.Random.Range(wonderData.minUpdateTime, wonderData.maxUpdateTime);
        SetDestination(wonderData.currentTarget);

        behaviorState = BehaviorState.Wonder;
    }

    private void StartSeekState()
    {
        seekData.currentCantFindTime = seekData.cantFindTime;
        seekData.lastTargetPosition = objective.transform.position;
        SetDestination(seekData.lastTargetPosition);

        behaviorState = BehaviorState.Seek;
    }

    private bool CanSeeObjective()
    {
        if (objective != null)
        {
            Vector3 direction = objective.transform.position - transform.position;
            direction.Normalize();
        
            RaycastHit hitInfo;
            if (Physics.Raycast(transform.position, direction, out hitInfo, viewDistance))
            {
                if(hitInfo.collider != null)
                {
                    GameObject hitRoot = hitInfo.collider.transform.root.gameObject;
        
                    if (hitRoot == objective)
                    {
                        Debug.DrawLine(transform.position, hitInfo.point, Color.green, 0.2f);
                        return true;
                    }
        
                    if (hitInfo.collider.gameObject == objective)
                    {
                        Debug.DrawLine(transform.position, hitInfo.point, Color.green, 1.0f);
                        return true;
                    }
                }
            }
        }
        return false;
    }

    private void DoWonder()
    {
        wonderData.currentUpdateTime -= Time.deltaTime;

        if(wonderData.currentUpdateTime <= 0.0f || Vector3.Distance(transform.position, wonderData.currentTarget) <= 1.0f)
        {
            StartWonder();
        }

        if(CanSeeObjective())
        {
            StartSeekState();
        }
    }

    private void DoSeek()
    {
        if(!CanSeeObjective())
        {
            seekData.currentCantFindTime -= Time.deltaTime;

            if (seekData.currentCantFindTime <= 0.0f)
            {
                StartWonder();
                return;
            }
        }
        else
        {
            seekData.currentCantFindTime = seekData.cantFindTime;
            seekData.lastTargetPosition = objective.transform.position;
        }
        SetDestination(seekData.lastTargetPosition);
    }
}
