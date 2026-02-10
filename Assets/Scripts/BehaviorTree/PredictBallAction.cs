using System;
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
    
    public LayerMask predictLayer;
    private ContactFilter2D filter;
    
    private Rigidbody2D _rb;

    protected override Status OnStart()
    {
        Debug.Log("Start to Predict!");
        if (Self?.Value == null || Ball?.Value == null)
        {
            Debug.Log("NULL REFERENCE ON SELF AND BALL");
            return Status.Failure;
        }
        

        _rb = Ball.Value.GetComponent<Rigidbody2D>();
        if (_rb == null)
            return Status.Failure;
        
        predictLayer = LayerMask.GetMask("Predictions");
        
        filter = new ContactFilter2D
        {
            useTriggers = true,
            useLayerMask = true,
            layerMask = predictLayer
        };

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Debug.Log("DRAW~");
        Vector2 startPos = _rb.transform.position;
        Vector2 endPos = startPos +  _rb.linearVelocity * 14f;
        
        RaycastHit2D[] hits = new RaycastHit2D[1];
        int count = Physics2D.Linecast(startPos, endPos, filter, hits);

        if (count > 0 && hits[0].collider.CompareTag("Predict"))
        {
            Predict.Value = hits[0].point;
            Debug.Log("Found Predicted Location.");
            return Status.Success;
        }
        
        return Status.Running;
    }

    protected override void OnEnd()
    {
        Debug.Log("Prediction End.");
    }

}

