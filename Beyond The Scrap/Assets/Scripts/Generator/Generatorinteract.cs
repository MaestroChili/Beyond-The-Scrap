using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GeneratorInteract : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TriggerDetector triggerDetector;
    [SerializeField] private GameObject prompt;
    [SerializeField] private GameObject popup;
    [SerializeField] private PipePuzzle puzzle;
    [SerializeField] private ParticleSystem generatorSparks;

    [Header("Audio")]
    [SerializeField] private AudioClip generatorOnSound;
    [SerializeField] private AudioClip generatorLoopSound;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;
    [SerializeField, Range(0f, 1f)] private float loopVolume = 0.7f;

    [Header("Settings")]
    [SerializeField] private float closeDelay = 0.8f;

    private AudioSource oneShotSource;
    private AudioSource loopSource;
    public bool solved = false;
    private bool open;

    private void Awake()
    {
        oneShotSource = gameObject.AddComponent<AudioSource>();
        oneShotSource.playOnAwake = false;
        oneShotSource.spatialBlend = 1f;
        oneShotSource.volume = loopVolume;

        loopSource = gameObject.AddComponent<AudioSource>();
        loopSource.playOnAwake = false;
        loopSource.loop = true;
        loopSource.spatialBlend = 1f;
        loopSource.volume = loopVolume;
    }

    private void Start()
    {
        popup.SetActive(false);
        if (generatorSparks != null) generatorSparks.Stop();
        puzzle.Solved += OnSolved;
    }

    private void OnDestroy()
    {
        if (puzzle != null) puzzle.Solved -= OnSolved;
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (solved || Keyboard.current == null) return;

        if (prompt != null)
            prompt.SetActive(triggerDetector.playerInRange && !open);

        if (!open)
        {
            if (triggerDetector.playerInRange && Keyboard.current.eKey.wasPressedThisFrame)
                Open();
        }
        else if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
        }
    }

    private void Open()
    {
        open = true;
        popup.SetActive(true);
        puzzle.Begin();
        Time.timeScale = 0f; 
    }

    private void Close()
    {
        open = false;
        popup.SetActive(false);
        puzzle.End();
        Time.timeScale = 1f;
    }

    private void OnSolved()
    {
        solved = true;
        if (prompt != null) prompt.SetActive(false);
        StartCoroutine(FinishRoutine());
    }

    private IEnumerator FinishRoutine()
    {
        yield return new WaitForSecondsRealtime(closeDelay);
        Close();
        if (generatorSparks != null) generatorSparks.Play();

        if (generatorOnSound != null)
            oneShotSource.PlayOneShot(generatorOnSound, volume);
        if (generatorLoopSound != null)
        {
            loopSource.clip = generatorLoopSound;
            loopSource.volume = loopVolume;
            loopSource.Play();
        }
    }
}