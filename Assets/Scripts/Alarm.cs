using UnityEngine;
using System.Collections;

public class Alarm : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private float _maxVolume = 1f;
    [SerializeField] private float _fadeDuration = 2f;

    private Coroutine _volumeCoroutine;

    private void Start()
    {
        if (_audioSource == null)
            _audioSource = GetComponent<AudioSource>();

        _audioSource.volume = 0f;
        _audioSource.loop = true;
        _audioSource.Play();
    }

    public void TurnOn()
    {
        if (_volumeCoroutine != null)
            StopCoroutine(_volumeCoroutine);

        _volumeCoroutine = StartCoroutine(ChangeVolume(_maxVolume));
    }

    public void TurnOff()
    {
        if (_volumeCoroutine != null)
            StopCoroutine(_volumeCoroutine);

        _volumeCoroutine = StartCoroutine(ChangeVolume(0f));
    }

    private IEnumerator ChangeVolume(float target)
    {
        float startVolume = _audioSource.volume;
        float elapsed = 0f;

        while (elapsed < _fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / _fadeDuration;
            _audioSource.volume = Mathf.Lerp(startVolume, target, t);

            yield return null;
        }

        _audioSource.volume = target;
        _volumeCoroutine = null;
    }
}