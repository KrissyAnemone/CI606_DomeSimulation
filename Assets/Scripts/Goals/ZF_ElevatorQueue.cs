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

        }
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
    bool CheckCollision(Collider collision)
    {
        if (!collision.gameObject.CompareTag("NPC")) return false;
        ZF_NPC_Pathfinding npc = collision.gameObject.GetComponent<ZF_NPC_Pathfinding>();
        if (!npc) return false;

        if (npc.lastSetGO == gameObject) return true;
        return false;
    }
}
