using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AMod_ByStatValue : ActionMod
{
    [SerializeField] StatType targetStat;
    [SerializeField] float threshold;
    [SerializeField] float interval;
    [SerializeField,Header("0‚È‚çãŒÀ‚È‚µ")] int maxCount;
    [SerializeField] bool checkOwner;
    [SerializeField] bool onlyAttack;

    public override Action.ActionStatus[] ModifyAction(Action.ActionStatus statusRef, Action.ActionStatus[] actionsStatus)
    {
        if (!statusRef.DoesAttack() && onlyAttack) return actionsStatus;
        float statValue = 0;
        int count = 0;
        if (checkOwner)
        {
            statValue = statusRef.actionOwner.CharaStatus().GetStatValue(targetStat);
            count = (int)((statValue - threshold) / interval);
            if (maxCount > 0) count = count.Limit(maxCount);
            InfoText.inst.AddDebugText($"{targetStat.ToString()}({statValue} {interval}‚É‚Â‚«(Å‘å{maxCount}‰ñ) => {count}");
            if (count <= 0) return actionsStatus;
        }

        for (int i = 0; i < statusRef.actionTargets.Count; i++)
        {
            if (!checkOwner)
            {
                statValue = statusRef.actionTargets[i].CharaStatus().GetStatValue(targetStat);
                count = (int)((statValue - threshold) / interval);
                if (maxCount > 0) count = count.Limit(maxCount);
                InfoText.inst.AddDebugText($"{targetStat.ToString()}({statValue} {interval}‚É‚Â‚«(Å‘å{maxCount}‰ñ) => {count}");
                if (count <= 0) continue;
            }
            for (int j = 0; j < count; j++)
            {
                actionsStatus[i] = actionsStatus[i].Modify(actionModStatus);
            }
        }
        return actionsStatus;
    }
}
