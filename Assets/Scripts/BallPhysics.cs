using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class BallPhysics : MonoBehaviour
{
    [SerializeField] public Rigidbody2D _rb;
    [SerializeField] private float _speed;
    
    float _xVelocity;

    private void Start()
    {
        _rb.gravityScale = 0.0f;
        _rb.AddForce(Vector2.left * _speed, ForceMode2D.Impulse);
    }

    private void FixedUpdate()
    {
        _xVelocity = _rb.linearVelocityX;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        Vector2 randomAngle = new Vector2(0f, Random.Range(-60f, 60f)).normalized;
        if (other.gameObject.CompareTag("Player"))
        {
            if (_xVelocity < 0)
            {
                _rb.AddForce(Vector2.right * _speed + randomAngle , ForceMode2D.Impulse);
            }
            else
            {
                _rb.AddForce(Vector2.left * _speed + randomAngle, ForceMode2D.Impulse);
            }
        }

        if (other.gameObject.CompareTag("Wall"))
        {
            
        }

        if (other.gameObject.CompareTag("Lose"))
        {
            
        }
    }
}
