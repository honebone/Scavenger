using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AMod_Hunter_Hunt : ActionMod
{
    [SerializeField] int ATKModPerACC = 1;
    [SerializeField]
    float maxATKMod;
    public override Action.ActionStatus[] ModifyAction(Action.ActionStatus statusRef, Action.ActionStatus[] actionsStatus)
    {
        Character.CharacterStatus ownerStatus = statusRef.actionOwner.CharaStatus();
        actionModStatus.ATKMod = Mathf.Clamp((ownerStatus.ACC - 100) * ATKModPerACC, 0, maxATKMod);
        for (int i = 0; i < statusRef.actionTargets.Count; i++)
        {
            actionsStatus[i] = actionsStatus[i].Modify(actionModStatus);
        }
        return actionsStatus;
    }
}
