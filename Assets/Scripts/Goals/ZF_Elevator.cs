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

    [SerializeField] float speed;
    [SerializeField] int capacity;

    public bool waitingToClose = false;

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

        Invoke(nameof(TestTrip), 3f); // Test Trip
    }
    private void Update()
    {
        if (inTrip) MoveTrip();
    }
    void MoveTrip()
    {
        transform.Translate(new(0, speed * Time.deltaTime, 0));
        float difference = transform.position.y - objective.y;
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
        }
    }




    void OpenDoors()
    {
        anim?.Play("Open");
    }
    void CloseDoors()
    {
        anim?.Play("Close");
    }

    public void StartTrip(Transform point)
    {
        CloseDoors(); // Close Doors
        objective = point.position; // Set Desired Position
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
}
