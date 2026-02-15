using UnityEngine;
using UnityEngine.Events;

public class ThiefDetector : MonoBehaviour
{
    [SerializeField] private string _thiefTag = "Thief";

    public UnityEvent OnThiefEnter;
    public UnityEvent OnThiefExit;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(_thiefTag))
            OnThiefEnter?.Invoke();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(_thiefTag))
            OnThiefExit?.Invoke();
    }
}