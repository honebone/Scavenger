using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class StEU_Sniper_Bullet : PA_StatusEffect
{
    [SerializeField] Action.ActionStatus actionStatus;
    [SerializeField] CharactersManager.SearchCharaCondition condition;
    [SerializeField] CharactersManager.SearchCharaCondition randAttackTarget;

    public override void OnSomeoneAttack(List<Action.OnAttackParams> onAttackParamsList)
    {
        if (onAttackParamsList == null || onAttackParamsList.Count == 0) return;
        if (!charactersManager.ExamineCharacter(onAttackParamsList[0].actionParams.owner, condition, character)) return;
        if (!onAttackParamsList[0].actionParams.actionStatus.abilityEffect) return;

        List<Character> pool = onAttackParamsList.Select(p => p.actionParams.target).Where(c => c.CheckAlive() && !c.IsObstacle()).ToList();
        if (pool.Count > 0)
        {
            Enqueue(actionStatus, true, pool, 1);
        }
        else
        {
            Enqueue_SearchTarget(actionStatus, randAttackTarget, 1);
        }

        AddStack(-1);
    }

    public override void OnAddStack(int add)
    {
        if (add < 0 && StEStatus.stack == 1) Log("ÅŒã‚Ì1”­");
    }

    public override string GetAdditionalInfo()
    {
        return actionStatus.GetInfo();
    }

    public override string GetCurrentStateInfo()
    {
        return $"Žc‚è{StEStatus.stack}”­";
    }
}
