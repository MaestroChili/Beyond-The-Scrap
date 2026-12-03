using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [SerializeField] private AudioClip music;
    [SerializeField, Range(0f, 1f)] private float volume = 0.4f;
    [SerializeField] private float fadeInTime = 2f;

    private AudioSource source;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        source = GetComponent<AudioSource>();
        source.clip = music;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = 0f;
        source.Play();
    }

    private void Update()
    {
        if (source.volume < volume)
            source.volume = Mathf.MoveTowards(source.volume, volume,
                (volume / Mathf.Max(fadeInTime, 0.01f)) * Time.unscaledDeltaTime);
        else
            source.volume = volume;
    }
}