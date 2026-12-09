using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class ZF_ElevatorQueue : MonoBehaviour
{
    [SerializeField] Transform point;
    [SerializeField] ZF_Elevator elevator;

    List<ZF_NPC_Pathfinding> npcList;

    private bool waitingForElevator = false;
    private void Start()
    {
        npcList = new List<ZF_NPC_Pathfinding>();
    }

    private void OnTriggerEnter(Collider other)
    {
        GameObject obj = other.gameObject;
        if (obj.CompareTag("NPC"))
        {
            ZF_NPC_Pathfinding npc = obj.GetComponent<ZF_NPC_Pathfinding>();
            if (npc) npcList.Add(npc);
            //npc.eventControlled = true;
        }
    }

    void npcEnter(ZF_NPC_Pathfinding npc)
    {
        
    }

    private void Update()
    {
        if (!waitingForElevator) return;
        
        if (!elevator.GetInTrip() && !elevator.waitingToClose)
        {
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
        // Choose npcs to go inside elevator

        // Tell elevator to go up
    }
}
