using Unity.VisualScripting;
using UnityEngine;

public class ZF_NPC_Space : MonoBehaviour
{
    [SerializeField] Transform npcParent;
    ZF_NPC_Pathfinding npc = null;

    public void AttachNPC(ZF_NPC_Pathfinding newNPC)
    {
        npc = newNPC;

        npc.transform.parent = transform;
        npc.transform.position = transform.position;
        npc.agent.enabled = false;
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

    public void DirectNPC(ZF_NPC_Pathfinding newNPC)
    {
        npc = newNPC;
        npc.eventControlled = true;
        npc.agent.destination = transform.position;

        WaitForPCNear();

    }

    void WaitForPCNear()
    {
        if (npc == null) return;
        float distance = Vector3.Distance(transform.position, npc.transform.position);
        if (distance < 2)
        {
            AttachNPC(npc);
            return;
        }
        else Invoke(nameof(WaitForPCNear), 1f);
    }
}
