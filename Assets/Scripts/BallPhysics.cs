using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class BallPhysics : MonoBehaviour
{
    [SerializeField] public Rigidbody2D _rb;
    [SerializeField] private float _speed;
    
    float _minYSpeed = 2f;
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
        Vector2 randomAngle = new Vector2(0f, Random.Range(-75f, 75f)).normalized;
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
            Vector2 v = _rb.linearVelocity;
            Vector2 n = other.GetContact(0).normal;

            v = Vector2.Reflect(v, n);
            
            // If it's a mostly-horizontal surface (normal points up/down)
            if (Mathf.Abs(n.y) > 0.9f && Mathf.Abs(v.y) < _minYSpeed)
                v.y = Mathf.Sign(v.y == 0 ? -n.y : v.y) * _minYSpeed;

            _rb.linearVelocity = v;
        }

        if (other.gameObject.CompareTag("Lose"))
        {
            Destroy(gameObject);
        }
    }
    
    void OnDrawGizmos()
    {
        Vector2 start = _rb.position;
        Vector2 end   = start + _rb.linearVelocity * 15f;

        Gizmos.color = Color.green;
        Gizmos.DrawLine(start, end);
    }
}
