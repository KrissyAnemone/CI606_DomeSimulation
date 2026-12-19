using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class ZF_ElevatorQueue : MonoBehaviour
{
    [SerializeField] Transform point;
    [SerializeField] Transform nextPoint;
    [SerializeField] ZF_Elevator elevator;

    private List<ZF_NPC_Pathfinding> npcList;

    //private bool waitingForElevator = false;
    private void Start()
    {
        npcList = new List<ZF_NPC_Pathfinding>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (CheckCollision(other))
        {
            ZF_NPC_Pathfinding npc = other.GetComponent<ZF_NPC_Pathfinding>();
            if (npc) npcEnter(npc);

            //waitingForElevator = true;
        }

        /*GameObject obj = other.gameObject;
        if (obj.CompareTag("NPC"))
        {
            ZF_NPC_Pathfinding npc = obj.GetComponent<ZF_NPC_Pathfinding>();
            if (npc) npcEnter(npc);

            //waitingForElevator = true;
        }*/
    }

    void npcEnter(ZF_NPC_Pathfinding npc)
    {
        npcList.Add(npc);
        npc.eventControlled = true;
        npc.agent.destination = transform.position;
        npc.lastWP = gameObject;
        npc.lastSetGO = npc.goal.GetNextWaypointPos(npc.isHandicapped, gameObject);
        //Debug.Log("Queue Set");
    }

    private void Update()
    {
        WaitForElevator();
    }

    void WaitForElevator()
    {
        if (npcList.Count == 0) return;
        if (elevator.transform.position.y == point.transform.position.y)
        {
            // Board them
            Invoke(nameof(BoardNPCs), elevator.GetAnimLength());
        }
    }

    void BoardNPCs()
    {
        // Get number of npcs to board
        int numBoard = elevator.GetCapacity() - elevator.numNPCs;
        if (numBoard > npcList.Count) numBoard = npcList.Count;


        // Loop through and add npcs to elevator numBoard times
        ZF_NPC_Pathfinding[] npcAr = npcList.ToArray();

        int i = 0;
        foreach (ZF_NPC_Pathfinding npc in npcAr)
        {
            if (!(i < numBoard)) return;

            elevator.BoardNPC(npc);
            npcList.Remove(npc);

            i++;
        }
    }



    /*void npcEnter(ZF_NPC_Pathfinding npc)
    {
        npcList.Add(npc);
        npc.eventControlled = true;
        npc.agent.destination = transform.position;
        Debug.Log("Set control");
    }

    private void Update()
    {
        if (!waitingForElevator) return;
        
        if (elevator.transform.position.y == point.position.y)
        {
            //Debug.Log("Already there");
            elevator.OpenDoors();
            EnterElevator();
            waitingForElevator = false;
        }
        else if (!elevator.GetInTrip() && !elevator.waitingToClose)
        {
            //Debug.Log("Call");
            Invoke(nameof(CallElevator), elevator.GetAnimLength());
        }
        
    }

    void CallElevator()
    {
        if (!elevator.GetInTrip() && !elevator.waitingToClose)
        {
            waitingForElevator = false;
            elevator.Call(point);
            elevator.callArived.AddListener(OnCallArrived);
        }
    }

    void OnCallArrived()
    {
        if (!elevator.CheckObjective(point.position)) return;
        elevator.callArived.RemoveListener(OnCallArrived);

        EnterElevator();
    }

    void EnterElevator()
    {
        // Choose npcs to go inside elevator
        int capacity = elevator.GetCapacity();
        List<ZF_NPC_Pathfinding> elevatorList = new List<ZF_NPC_Pathfinding>();

        ZF_NPC_Pathfinding[] npcAr = npcList.ToArray();
        for (int i = 0; i < capacity; i++)
        {
            if (i == npcAr.Length || npcAr[i] == null) break;

            ZF_NPC_Pathfinding npc = npcAr[i];

            npcList.Remove(npc);
            elevatorList.Add(npc);
        }

        if (elevatorList.Count == 0) return;

        foreach (ZF_NPC_Pathfinding npc in elevatorList)
        {
            npc.eventControlled = true;
            npc.GetComponent<Rigidbody>().isKinematic = false;
            npc.agent.SetDestination(elevator.CentrePoint.transform.position);
        }

        // Tell elevator to go up after all npcs have boarded

        elevator.TriggerWaitForBoarding(elevatorList.ToArray(), nextPoint);

    }*/

    bool WayPointFunction(Collider collision)
    {
        // Check if collided with PC
        if (!collision.gameObject.CompareTag("NPC")) return false;
        ZF_NPC_Pathfinding npc = collision.gameObject.GetComponent<ZF_NPC_Pathfinding>();
        if (!npc) return false;

        if (!npc.inGroup || npc.leader == npc.gameObject) // Continue if alone or leader
        {
            Vector3 destination = npc.agent.destination;
            destination.y = transform.position.y;

            if (destination != transform.position || npc.lastSetGO != gameObject) // Continue if this waypoint was the destination of that npc
            {
                /*if (destination == npc.goal.GetWaypointArray(npc.isHandicapped)[0].transform.position) // If npc is doing to first waypoint, double check there aren't any more valid waypoints
                {
                    Debug.Log("TRIGGERED");
                    npc.goal.GetFirstWaypoint(npc);
                }*/
                return false;
            }

            // Get next waypoint and set it in npc
            GameObject nextwaypoint = npc.goal.GetNextWaypointPos(npc.isHandicapped, gameObject);
            //npc.SetGoal(nextwaypoint);
            npc.lastSetGO = nextwaypoint;
            npc.lastWP = gameObject;

            return true;

            //Debug.Log("NEXT");
        }

        if (npc.lastSetGO != gameObject) return false;
        return true;
    }

    bool CheckCollision(Collider collision)
    {
        if (!collision.gameObject.CompareTag("NPC")) return false;
        ZF_NPC_Pathfinding npc = collision.gameObject.GetComponent<ZF_NPC_Pathfinding>();
        if (!npc) return false;

        if (npc.lastSetGO == gameObject) return true;
        return false;
    }
}
