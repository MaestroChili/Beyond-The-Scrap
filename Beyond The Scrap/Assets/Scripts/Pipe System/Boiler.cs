using UnityEngine;
using System.Collections;

public class Boiler : HeatItem
{
    public GameObject prompt;
    [SerializeField]
    private TriggerDetector triggerDetector;

    [SerializeField]
    private Sprite hotSprite;
    [SerializeField]
    private Sprite coldSprite;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip boilerOffClip;
    [SerializeField] private AudioClip boilerRunningClip;

    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private float runningVolume = 1f;

    private Coroutine fadeRoutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        prompt.SetActive(triggerDetector.playerInRange);

        if (triggerDetector.playerInRange) {
            // display the interaction menu
            if (Input.GetKeyDown(KeyCode.E))
            {
                ToggleHeat();
                if (this.hot) {
                    sr.sprite = hotSprite;
                    if (!audioSource.isPlaying)
                    {
                        audioSource.volume = 1f;
                        audioSource.Play();
                    }
                } else {
                    sr.sprite = coldSprite;
                    if (fadeRoutine != null)
                    {
                        StopCoroutine(fadeRoutine);
                    }
                    fadeRoutine = StartCoroutine(FadeOutAndStop(fadeDuration));
                }
            }
        }
    }

    private IEnumerator FadeOutAndStop(float duration)
    {
        float startVolume = audioSource.volume;

        if (duration <= 0f || startVolume <= 0f)
        {
            audioSource.volume = 0f;
            audioSource.Stop();
            fadeRoutine = null;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            audioSource.volume = Mathf.Lerp(startVolume, 0f, t);
            yield return null;
        }

        audioSource.volume = 0f;
        audioSource.Stop();
        fadeRoutine = null;
    }
}
