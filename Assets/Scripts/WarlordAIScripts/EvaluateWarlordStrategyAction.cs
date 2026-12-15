using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Evaluate Warlord Strategy", story: "Evaluate the current battle state, read the Warlord's behaviour profile and available special abilities, and determine the best action for the Warlord.", category: "Action", id: "a9324c89d3630a9da099fd3878bb0ff5")]
public partial class EvaluateWarlordStrategyAction : Action
{

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

