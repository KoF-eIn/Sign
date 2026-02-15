using UnityEngine;

public class AlarmSystem : MonoBehaviour
{
    [Header("Settings signalize")]
    [SerializeField] private float _maxVolume = 1f;  
    [SerializeField] private float _fadeSpeed = 0.5f;        

    private AudioSource _audioSource;  
    
    private float _targetVolume = 0f;  
    
    private int _thievesInside = 0;                         

    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();

        if (_audioSource == null)
        {
            return;
        }

        _audioSource.volume = 0f;
        _audioSource.loop = true;
        _audioSource.Play();
    }

    private void Update()
    {
        _audioSource.volume = Mathf.MoveTowards(_audioSource.volume, _targetVolume, _fadeSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Thief"))
        {
            _thievesInside++;

            if (_thievesInside > 0) _targetVolume = _maxVolume;
        }
    }

    private void OnTriggerExit(Collider other)
    {

        if (other.CompareTag("Thief"))
        {
            _thievesInside--;

            if (_thievesInside <= 0)
            {
                _thievesInside = 0;
                _targetVolume = 0f;
            }
        }
    }
}