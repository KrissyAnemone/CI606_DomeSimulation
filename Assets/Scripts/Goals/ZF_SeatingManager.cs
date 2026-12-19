using System.Collections.Generic;
using UnityEngine;

public class ZF_SeatingManager : MonoBehaviour
{
    [SerializeField] ZF_NPC_Space[] spaces;

    private void OnTriggerEnter(Collider other)
    {
        if (CheckCollision(other))
        {
            ZF_NPC_Pathfinding npc = other.GetComponent<ZF_NPC_Pathfinding>();
            if (npc) DirectNPC(npc);

        }
    }

    ZF_NPC_Space FindSpace()
    {
        foreach (ZF_NPC_Space space in spaces)
        {
            if (!space.IsSpaceOccupied())
            {
                return space;
            }
        }
        return null;
    }

    bool CheckCollision(Collider collision)
    {
        if (!collision.gameObject.CompareTag("NPC")) return false;
        ZF_NPC_Pathfinding npc = collision.gameObject.GetComponent<ZF_NPC_Pathfinding>();
        if (!npc) return false;

        if (npc.lastSetGO == gameObject) return true;
        return false;
    }

    void DirectNPC(ZF_NPC_Pathfinding npc)
    {
        ZF_NPC_Space space = FindSpace();

        npc.lastWP = gameObject;

        if (space != null) space.DirectNPC(npc);
    }
}
