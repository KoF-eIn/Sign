// ThiefMovement.cs
using UnityEngine;

public class ThiefMovement : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;

    private int _direction = 0;

    public void MoveForward() => _direction = 1;
    public void MoveBackward() => _direction = -1;
    public void Stop() => _direction = 0;

    private void Update()
    {
        if (_direction != 0)
        {
            Vector3 move = transform.forward * _direction * _speed * Time.deltaTime;
            transform.Translate(move, Space.World);
        }
    }
}