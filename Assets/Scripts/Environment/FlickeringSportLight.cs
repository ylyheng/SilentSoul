using UnityEngine;

[RequireComponent(typeof(Light))]
public class FlickeringSpotlight : MonoBehaviour
{
    [Header("Flicker")]
    [SerializeField] private float baseIntensity = 5f;
    [SerializeField] private Vector2 intensityRange = new Vector2(0.2f, 1f);
    [SerializeField] private Vector2 intervalRange = new Vector2(0.05f, 0.3f);
    [SerializeField, Range(0f, 1f)] private float blackoutChance = 0.15f;

    [Header("Audio (auto replay, 3D)")]
    [SerializeField] private bool playAudio = true;
    [SerializeField] private AudioClip flickerClip;
    [SerializeField] private bool loopAudio = true;

    [Tooltip("Optional. Auto-created on this GameObject if left empty.")]
    [SerializeField] private AudioSource audioSource;

    [Header("Audio Settings")]
    [SerializeField, Range(0f, 1f)] private float volume = 1f;
    [SerializeField, Range(0f, 1f)] private float spatialBlend = 1f;
    [SerializeField] private float minDistance = 1f;
    [SerializeField] private float maxDistance = 15f;
    [SerializeField] private AudioRolloffMode rolloffMode = AudioRolloffMode.Linear;

    private Light _light;
    private float _timer;

    private void Awake()
    {
        _light = GetComponent<Light>();
        _light.intensity = baseIntensity;
        _timer = Random.Range(intervalRange.x, intervalRange.y);

        if (playAudio && flickerClip != null)
        {
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();

            audioSource.clip = flickerClip;
            audioSource.loop = loopAudio;
            audioSource.volume = volume;

            // 3D setup
            audioSource.spatialBlend = spatialBlend;
            audioSource.minDistance = minDistance;
            audioSource.maxDistance = maxDistance;
            audioSource.rolloffMode = rolloffMode;

            audioSource.Play();
        }
    }

    private void Update()
    {
        _timer -= Time.deltaTime;
        if (_timer > 0f) return;

        _timer = Random.Range(intervalRange.x, intervalRange.y);

        if (Random.value < blackoutChance)
            _light.intensity = 0f;
        else
            _light.intensity = baseIntensity * Random.Range(intensityRange.x, intensityRange.y);
    }
}