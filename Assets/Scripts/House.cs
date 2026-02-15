// House.cs
using UnityEngine;

public class House : MonoBehaviour
{
    [SerializeField] private ThiefDetector _detector;
    [SerializeField] private Alarm _alarm;

    private void OnEnable()
    {
        _detector.OnThiefEnter.AddListener(_alarm.TurnOn);
        _detector.OnThiefExit.AddListener(_alarm.TurnOff);
    }

    private void OnDisable()
    {
        _detector.OnThiefEnter.RemoveListener(_alarm.TurnOn);
        _detector.OnThiefExit.RemoveListener(_alarm.TurnOff);
    }
}