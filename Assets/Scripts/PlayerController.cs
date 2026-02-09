
using Unity.Behavior;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private bool _isBot;
    [SerializeField] private float _speed;
    
    PlayerInput _playerInput;

    private float _y;
    
    BehaviorGraphAgent _behaviorGraphAgent;
    
    PredictBallAction _predictBallAction;
    GoToPredictedAction _goToPredictedAction;


    private void Awake()
    {
        _playerInput = new PlayerInput();
    }

    private void Start()
    {
        if (_isBot)
        {
            _behaviorGraphAgent = GetComponent<BehaviorGraphAgent>();
            _behaviorGraphAgent.Graph.Start();
        }
    }

    private void OnEnable()
    {
        _playerInput.Enable();
        
        _playerInput.InGame.UpDown.started += ctx =>
        {
            _y = ctx.ReadValue<float>();
        };
        
        _playerInput.InGame.UpDown.canceled += _ =>
        {
            _y = 0;
        };
        
    }

    private void OnDisable()
    {
        _playerInput.Disable();
    }

    private void FixedUpdate()
    {
        if (!_isBot)
        {
            HandlePlayerInput(_y);
        }
    }

    void HandlePlayerInput(float inputValue)
    {
        if (inputValue == 0f) return;
        
        transform.position += new Vector3(0f, inputValue * _speed * Time.deltaTime, 0f);
    }

    public void PredictBall(Rigidbody2D b)
    {
        Debug.Log("Balls");
    }
}
