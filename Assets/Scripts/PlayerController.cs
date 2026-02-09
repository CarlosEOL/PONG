
using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private bool _isBot;
    [SerializeField] private float _speed;
    
    PlayerInput _playerInput;

    private float _y;


    private void Start()
    {
        _playerInput = new PlayerInput();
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
        else
        {
            // Bot Behavior Tree
        }
    }

    void HandlePlayerInput(float inputValue)
    {
        if (inputValue == 0f) return;
        
        transform.position += new Vector3(inputValue * _speed * Time.deltaTime, 0f, 0f);
    }
    
}
