using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Evaluate Warlord Strategy", 
    story: "Evaluate the Warlord profile and select a combat strategy.", 
    category: "Action", 
    id: "a9324c89d3630a9da099fd3878bb0ff5"
)]
public partial class EvaluateWarlordStrategyAction : Action
{
    public enum WarlordActionType
        {
        Attack,
        Defend,
        Adapt, 
        ApplyDebuff
    }

    public WarlordActionType actionType;

    protected override Status OnStart()
    {
        Debug.Log("EvaluateWarlordStrategyAction executed");

        switch (WarlordData.instance.BehaviourProfile)
        {
            case WarlordData.WarlordBehaviourProfile.Aggressive:
                actionType = WarlordActionType.Attack;
                break;

            case WarlordData.WarlordBehaviourProfile.Controller:
                actionType = WarlordActionType.Adapt;
                break;

            case WarlordData.WarlordBehaviourProfile.Defensive:
                actionType = WarlordActionType.Defend;
                break;

            case WarlordData.WarlordBehaviourProfile.Tactical:
                actionType = WarlordActionType.Defend;
                break;
        }

        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

