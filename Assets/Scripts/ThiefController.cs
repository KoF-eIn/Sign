using UnityEngine;

public class ThiefController : MonoBehaviour
{
    [Tooltip("Speed")]
    [SerializeField] private float _speed = 5f;

    private int _direction = 0;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            _direction = 1;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            _direction = -1;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            _direction = 0;
        }

        if (Input.GetKeyDown(KeyCode.Keypad1))
        {
            _direction = 1;
        }
        else if (Input.GetKeyDown(KeyCode.Keypad2))
        {
            _direction = -1;
        }
        else if (Input.GetKeyDown(KeyCode.Keypad0))
        {
            _direction = 0;
        }

        if (_direction != 0)
        {
            Vector3 move = transform.forward * _direction * _speed * Time.deltaTime;
            transform.Translate(move, Space.World);
        }
    }
}