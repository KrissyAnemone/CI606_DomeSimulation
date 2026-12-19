using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;

public class ZF_NPC_Pathfinding : MonoBehaviour
{
    public ZF_Goal goal;
    public NavMeshAgent agent;
    public int npcID;
    public List<ZF_NPC_Pathfinding> npcGroup;
    public bool inGroup;
    public GameObject leader;
    public ZF_NPC_Pathfinding leaderScript;

    private NavMeshAgent leaderAgent;

    public bool eventControlled = false;
    
    public bool allowElevatorPickup = false;

    public GameObject lastWP = null;
    public GameObject lastSetGO = null;

    public Rigidbody rigidBody;

    // Editor Variables
    [Header("Editor Variables")]
    [SerializeField] float startSpeed;
    [SerializeField] float LeaderWaitSpeedReduction = 2;
    [SerializeField] float FollowerCatchupSpeedIncrease = 3;
    public bool isHandicapped;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        GetComponent<Rigidbody>().isKinematic = true;
        agent.speed = startSpeed;
    }

    public float GetBaseSpeed()
    {
        return startSpeed;
    }

    public void SetGoal(GameObject newGoal) // By GameObject
    {
        if (!agent) agent = GetComponent<NavMeshAgent>();

        agent.SetDestination(newGoal.transform.position);
        lastSetGO = newGoal;
    }

    public void SetGoal(ZF_NPC_Pathfinding leader)
    {
        if (!agent) agent = GetComponent<NavMeshAgent>();


        if (!leaderScript.eventControlled)
        {
            agent.SetDestination(leader.transform.position);
            lastSetGO = leaderScript.lastSetGO;
        }
        else
        {
            //lastSetGO = leader.lastWP;
            agent.SetDestination(lastSetGO.transform.position);
        }
    }
    public void SetGoal(ZF_Goal newGoal) // By Goal Script
    {
        if (!agent) agent = GetComponent<NavMeshAgent>();
        goal = newGoal;
        //if (goal) agent.SetDestination(goal.transform.position);
    }

    /*public void SetGoal(Vector3 newGoal) // By position
    {
        agent.SetDestination(newGoal);
    }*/

    public void ContinueFromEventControl()
    {
        eventControlled = false;
        //GetComponent<Rigidbody>().isKinematic = true;
        //if (lastWP == null) return;
        //SetGoal(goal.GetNextWaypointPos(isHandicapped, lastWP));
        SetGoal(lastSetGO);
    }
    
    private void Update()
    {
        if (eventControlled)
        {
            agent.speed = startSpeed;
            return; // If controlled by a seperate 'event' then don't intefere with speed and pathfinding
        }


        if (inGroup && leader && leader != gameObject)
        {
            if (leaderAgent.enabled && !leaderScript.eventControlled) SetGoal(leaderScript);
            else agent.destination = lastSetGO.transform.position;
        }
        if (leader == gameObject)
        {
            if (LeaderTooAhead(2)) agent.speed = startSpeed - LeaderWaitSpeedReduction;
            else agent.speed = startSpeed;
        }
    }

    public void UpdateLeader() // Set leader of group as slowest
    {
        if (!leader) leader = npcGroup[0].gameObject;

        float leaderSpeed = leader.GetComponent<NavMeshAgent>().speed;
        GameObject slowestMember = leader;
        foreach (ZF_NPC_Pathfinding npc in npcGroup)
        {
            float currentSpeed = npc.agent.speed;
            if (currentSpeed < leaderSpeed)
            {
                leaderSpeed = currentSpeed;
                slowestMember = npc.gameObject;
            }
        }

        leader = slowestMember;
        leaderAgent = leader.GetComponent<NavMeshAgent>();
        leaderScript = leader.GetComponent<ZF_NPC_Pathfinding>();

        foreach (ZF_NPC_Pathfinding npc in npcGroup)
        {
            npc.leader = leader;
            npc.leaderAgent = leaderAgent;
            npc.leaderScript = leaderScript;
        }


    }

    public void AddToGroup(ZF_NPC_Pathfinding addAI)
    {
        List<ZF_NPC_Pathfinding> currentList = npcGroup.ToList();
        foreach (ZF_NPC_Pathfinding ai in currentList)
        {
            ai.npcGroup.Add(addAI);
        }
        addAI.inGroup = true;
        addAI.npcGroup = npcGroup.ToList();
    }

    public void TriggerGroupLeaderCatchup()
    {
        foreach (ZF_NPC_Pathfinding npc in npcGroup)
        {
            if (npc.gameObject != leader) npc.agent.speed = leader.GetComponent<ZF_NPC_Pathfinding>().startSpeed + FollowerCatchupSpeedIncrease;
            //Debug.Log(leader.GetComponent<ZF_NPC_Pathfinding>().startSpeed);
        }
    }

    // Slow down if leader and too far
    bool LeaderTooAhead(float maxDistance)
    {
        float furthest = 0;
        foreach (ZF_NPC_Pathfinding ai in npcGroup)
        {
            if (ai == this) continue;

            float distance = Vector3.Distance(transform.position, ai.transform.position);
            if (distance > furthest) furthest = distance;
            if (furthest > maxDistance) return true;
        }

        return furthest > maxDistance;
    }

    public void SetFirstDestination()
    {
        if (leader == gameObject || !inGroup) // If alone or leader
        {
            SetGoal(goal.GetFirstWaypoint(this));
        }
    }


    public void OnPossess()
    {
        GetComponent<Rigidbody>().isKinematic = false;

        if (leader != gameObject)
        {
            // Remove this npc from group for all members of group
            ZF_NPC_Pathfinding[] npcGroupCopy = npcGroup.ToArray();
            foreach (ZF_NPC_Pathfinding npc in npcGroupCopy)
            {
                npc.npcGroup.Remove(this);
            }

            // Reset group status
            inGroup = false;
            leader = null;
        }
    }

    public void OnRelease()
    {
        GetComponent<Rigidbody>().isKinematic = true;
        SetGoal(goal.GetFirstWaypoint(this));
    }



}
