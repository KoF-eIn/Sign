// ThiefInputHandler.cs
using System.Runtime.CompilerServices;
using UnityEngine;

public class ThiefInputHandler : MonoBehaviour
{
    private const KeyCode ForwardKey = KeyCode.Alpha1;
    private const KeyCode BackwardKey = KeyCode.Alpha2;
    private const KeyCode StopKey = KeyCode.Alpha0;
    private const KeyCode ForwardKeyNumpad = KeyCode.Keypad1;
    private const KeyCode BackwardKeyNumpad = KeyCode.Keypad2;
    private const KeyCode StopKeyNumpad = KeyCode.Keypad1;

    [SerializeField] private ThiefMovement _thief;

    private void Update()
    {
        if (Input.GetKeyDown(ForwardKey) || Input.GetKeyDown(ForwardKeyNumpad))
            _thief.MoveForward();
        else if (Input.GetKeyDown(BackwardKey) || Input.GetKeyDown(BackwardKeyNumpad))
            _thief.MoveBackward();
        else if (Input.GetKeyDown(StopKey) || Input.GetKeyDown(StopKeyNumpad))
            _thief.Stop();
    }
}