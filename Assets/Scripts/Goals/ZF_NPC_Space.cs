using UnityEngine;

public class ZF_NPC_Space : MonoBehaviour
{
    [SerializeField] Transform npcParent;
    ZF_NPC_Pathfinding npc = null;

    public void AddNPC(ZF_NPC_Pathfinding newNPC)
    {
        if (npc == null)
        {
            npc = newNPC;

            npc.transform.parent = transform;
            npc.transform.position = transform.position;
            npc.agent.enabled = false;
        }
    }

    public ZF_NPC_Pathfinding DetatchNPC()
    {
        npc.transform.parent = npcParent;
        npc.agent.enabled = true;

        ZF_NPC_Pathfinding placeholderNPC = npc;
        npc = null;
        return placeholderNPC;
    }

    public bool IsSpaceOccupied()
    {
        return !(npc == null);
    }
}
