using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Eq_OnCRIT : Eq_Master
{
    [SerializeField] bool forEachCRIT;
    [SerializeField] bool onlyAbility;
    public override void OnDamage(List<Action.OnDamageParams> onDamageParamsList)
    {
        if (onDamageParamsList == null || onDamageParamsList.Count == 0) return;
        if (onlyAbility && !onDamageParamsList[0].ap.actionStatus.abilityEffect) return;
        for (int i = 0; i < onDamageParamsList.Count; i++)
        {
            if (onDamageParamsList[i].CRIT)
            {
                Activate();
                if (!forEachCRIT) break;
            }
        }
    }
}
