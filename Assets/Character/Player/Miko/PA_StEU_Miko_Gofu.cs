using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PA_StEU_Miko_Gofu : PA_StatusEffect
{
    [SerializeField] Action.ActionStatus actionStatus;
    [SerializeField] CharactersManager.SearchCharaCondition condition;
    [SerializeField] Action.ActionStatus ClearCD;
    [SerializeField] CharactersManager.SearchCharaCondition miko;

    public override void OnPAInit()
    {
        Enqueue_SearchTarget(actionStatus,condition);
    }

    public override void OnDie(Character killer)
    {
        Enqueue_SearchTarget(ClearCD, miko);
    }

    //public override string GetAdditionalInfo()
    //{
    //    return ClearCD.GetInfo();
    //}
}
