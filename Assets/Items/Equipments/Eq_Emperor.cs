using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Eq_Emperor : PA_Equipment
{
    [SerializeField] int initialCount = 1;
    [SerializeField] int countAddPerCRIT = 2;
    [SerializeField] Action.ActionStatus actionStatus;
    int count;
    public override void OnBattleStart()
    {
        count = initialCount;
    }

    public override void OnDamage(List<Action.OnDamageParams> onDamageParamsList)
    {
        if (onDamageParamsList == null || onDamageParamsList.Count == 0) return;
        if (!onDamageParamsList[0].ap.actionStatus.abilityEffect) return;

        List<Character> crit = onDamageParamsList.Where(d => d.ap.actionStatus.abilityEffect && d.CRIT).Select(d => d.ap.target).ToList();
        if (crit.Count == 0) return;

        List<Character> pool = crit.Where(c => c.CheckAlive()).ToList();
        if(pool.Count > 0)
        {
            for(int i=0;i<count;i++)
            {
                Enqueue(actionStatus, true, new List<Character> { pool.Choice() });
            }
        }
        count += countAddPerCRIT;
        LogCount(count, countAddPerCRIT);
    }

    public override void OnBattleEnd()
    {
        count = 0;
    }

    public override string GetPAInfo_Base()
    {
        return actionStatus.GetInfo();
    }

    public override string GetCurrentStateInfo()
    {
        return $"カウント：{count}";
    }
}
