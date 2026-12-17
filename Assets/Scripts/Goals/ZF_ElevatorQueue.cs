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
            if (npc) npcEnter(npc);

            waitingForElevator = true;
        }
    }

    void npcEnter(ZF_NPC_Pathfinding npc)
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

    }
}
