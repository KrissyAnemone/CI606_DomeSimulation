using NUnit.Framework;
using System;
using System.Drawing;
using UnityEngine;
using UnityEngine.Events;

public class ZF_Elevator : MonoBehaviour
{
    Animation anim;
    [SerializeField] GameObject doors;
    [SerializeField] AnimationClip openDoors;
    [SerializeField] AnimationClip closeDoors;
 
    [SerializeField] Transform[] points;
    [SerializeField] BoxCollider checkVolume;
    [SerializeField] Transform npcParent;
    public GameObject CentrePoint;

    [SerializeField] float speed;
    [SerializeField] int capacity;

    public bool waitingToClose = false;
    public bool waitingForBoarding = false;
    private ZF_NPC_Pathfinding[] boardingNPCs;

    private float animLength;
    private Vector3 objective;
    private bool inTrip = false;

    private bool called = false;
    public UnityEvent callArived = new UnityEvent();

    private void Start()
    {
        if (!openDoors || !closeDoors) return;

        animLength = openDoors.length;
        if (closeDoors.length > animLength) animLength = closeDoors.length;

        anim = doors.AddComponent<Animation>();
        anim.AddClip(openDoors, "Open");
        anim.AddClip(closeDoors, "Close");

        OpenDoors();

        //Invoke(nameof(TestTrip), 3f); // Test Trip
    }
    private void Update()
    {
        if (inTrip) MoveTrip();
    }

    void MoveTrip()
    {
        float difference = transform.position.y - objective.y;
        float tempSpeed = speed;
        if (difference > 0) tempSpeed *= -1;

        transform.Translate(new(0, tempSpeed * Time.deltaTime, 0));
        difference = transform.position.y - objective.y;
        if (Mathf.Abs(difference) < 0.1f)
        {
            transform.Translate(new(0, -difference, 0));
            inTrip = false;
            OpenDoors();
            if (!called)
            {
                waitingToClose = true;
                Invoke(nameof(WaitAndClose), animLength); // Close doors once NPCs all moved out
            }
            else
            {
                callArived.Invoke();
            }

            // Tell NPCs to move out
            if (boardingNPCs.Length == 0) return;
            foreach (ZF_NPC_Pathfinding npc in boardingNPCs)
            {
                npc.ContinueFromEventControl();
            }
        }
    }


    

    public void OpenDoors()
    {
        anim?.Play("Open");
    }
    public void CloseDoors()
    {
        anim?.Play("Close");
    }

    public void StartTrip(Transform point)
    {
        objective = point.position; // Set Desired Position
        StartTrip();
    }

    public void StartTrip()
    {
        CloseDoors(); // Close Doors
        Invoke(nameof(SetInTripTrue), animLength); // Wait for doors to close then set inMove to true
    }

    public void Call(Transform point)
    {
        called = true;
        StartTrip(point);
    }

    void SetInTripTrue()
    {
        inTrip = true;
    }
    public bool GetInTrip()
    {
        return inTrip;
    }
    public float GetAnimLength()
    {
        return animLength;
    }
    public bool CheckObjective(Vector3 point)
    {
        return (point == objective);
    }
    public int GetCapacity()
    {
        return capacity;
    }

    void TestTrip()
    {
        StartTrip(points[1]);
    }

    bool CheckEmpty()
    {
        foreach (Transform npc in npcParent.GetComponentsInChildren<Transform>())
        {
            CapsuleCollider capsule = npc.gameObject.GetComponent<CapsuleCollider>();
            if (capsule == null) continue;
            if (checkVolume.bounds.Intersects(capsule.bounds)) return false; // Overlaps with a character
        }
        return true; // Didn't overlap with any characters
    }

    bool CheckFullyBoarded()
    {
        int num = 0;
        foreach (Transform npc in npcParent.GetComponentsInChildren<Transform>())
        {
            CapsuleCollider capsule = npc.gameObject.GetComponent<CapsuleCollider>();
            if (capsule == null) continue;
            if (checkVolume.bounds.Intersects(capsule.bounds)) num++;
            if (num == boardingNPCs.Length) return true;
        }
        return false; // Number of npcs didn't reach capacity
    }

    void WaitAndClose() // Loop waiting 
    {
        if (!waitingToClose) return; // Loop cancelled
        Debug.Log("Elevator waiting to close...");
        if (CheckEmpty()) // Cancel loop and close doors once elevator is empty
        {
            waitingToClose = false;
            CloseDoors();
        }
        else Invoke(nameof(WaitAndClose), 1f); // Repeat after 1 second
    }

    void WaitForBoarding()
    {
        if (!waitingForBoarding) return; // Loop cancelled
        //Debug.Log("Elevator waiting to be filled...");
        if (CheckFullyBoarded()) // Cancel loop and close doors once all npcs have boarded
        {
            waitingForBoarding = false;
            Debug.Log($"Fully boarded {boardingNPCs.Length}");
            StartTrip();
        }
        else Invoke(nameof(WaitForBoarding), 1f);
    }

    public void TriggerWaitForBoarding(ZF_NPC_Pathfinding[] boardNPCs, Transform nextPoint)
    {
        if (boardNPCs.Length == 0) return;
        
        objective = nextPoint.position;
        boardingNPCs = new ZF_NPC_Pathfinding[boardNPCs.Length];
        boardingNPCs = boardNPCs;

        if (waitingForBoarding == false)
        {
            waitingForBoarding = true;
            WaitForBoarding();
            Debug.Log("Trigger Wait Board");
        }
        else
        {
            Debug.Log("Edit Wait Board");
        }
    }
}
