using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PredictBallAction", story: "[Self] [Predict] [Ball]", category: "Action",
    id: "e0a993734bbfb5ef31668f58fe83292b")]
public partial class PredictBallAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector2> Predict;
    [SerializeReference] public BlackboardVariable<GameObject> Ball;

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

