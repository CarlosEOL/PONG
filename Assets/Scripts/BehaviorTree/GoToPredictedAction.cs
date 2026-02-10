using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "GoToPredicted", story: "[Self] Moves to [Location]", category: "Action", id: "8371b74c491263f45ab6224d42373dbe")]
public partial class GoToPredictedAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector2> Location;

    private float _y;
    private float speed;
    
    protected override Status OnStart()
    {
        if (Self?.Value == null) return Status.Failure;
        
        Debug.Log("Moving to predicted location!");
        
        _y = Location.Value.y;
        speed = Self.Value.GetComponent<PlayerController>().GetSpeed();
        
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Self.Value.transform.position.y > _y)
        {
            Self.Value.transform.Translate(Vector2.down * speed * Time.deltaTime, Space.World);
            
        }
        
        if (Self.Value.transform.position.y < _y)
        {
            Self.Value.transform.Translate(Vector2.up * speed * Time.deltaTime, Space.World);
        }
        
        if (IsInRange())
        {
            return Status.Success;
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }

    bool IsInRange()
    {
        return Self.Value.transform.position.y < _y + 0.05f && Self.Value.transform.position.y > _y - 0.05f;
    }
}

