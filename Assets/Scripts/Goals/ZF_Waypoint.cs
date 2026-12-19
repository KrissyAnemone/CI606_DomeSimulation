using UnityEngine;

public class ZF_Waypoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider collision)
    {
        // Check if collided with PC
        if (!collision.gameObject.CompareTag("NPC")) return;
        ZF_NPC_Pathfinding npc = collision.gameObject.GetComponent<ZF_NPC_Pathfinding>();
        if (!npc) return;

        if (!npc.inGroup || npc.leader == npc.gameObject) // Continue if alone or leader
        {
            Vector3 destination = npc.agent.destination;
            destination.y = transform.position.y;

            if (destination != transform.position) // Continue if this waypoint was the destination of that npc
            {
                /*if (destination == npc.goal.GetWaypointArray(npc.isHandicapped)[0].transform.position) // If npc is doing to first waypoint, double check there aren't any more valid waypoints
                {
                    Debug.Log("TRIGGERED");
                    npc.goal.GetFirstWaypoint(npc);
                }*/
                return;
            }

            // Get next waypoint and set it in npc
            Vector3 nextwaypoint = npc.goal.GetNextWaypointPos(npc.isHandicapped, gameObject);
            npc.SetGoal(nextwaypoint);
            npc.lastWP = gameObject;

            //Debug.Log("NEXT");
        }
    }
}
