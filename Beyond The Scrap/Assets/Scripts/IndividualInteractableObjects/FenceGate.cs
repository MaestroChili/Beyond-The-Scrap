using UnityEngine;
using System.Collections;

public class FenceGate : MonoBehaviour
{
    public GameObject prompt;
    public GameObject lockedPrompt;
    public bool isClosed = true;

    private Coroutine hideMessageRoutine;
    
    [SerializeField]
    private Collider2D collider;

    private Collider2D selfCollider;

    [SerializeField]
    private TriggerDetector triggerDetector;

    [SerializeField]
    private Sprite opennedGate;

    private SpriteRenderer sr;

    [SerializeField]
    private GeneratorInteract generator;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip lockedGateClip;

    void Start() {
        selfCollider = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
    }
    
    void Update() {
        if (collider != null)
        {
            collider.enabled = !isClosed;
        }

        prompt.SetActive(triggerDetector.playerInRange);

        if (generator.solved && isClosed)
        {
            isClosed = false;
            sr.sprite = opennedGate;
            if (audioSource != null)
            {
                audioSource.Play();
            }
        }

        if (triggerDetector.playerInRange && isClosed) {
            if (Input.GetKeyDown(KeyCode.E))
            {
                // display a message to the player saying that this door can be openned in another way
                selfCollider.enabled = false;
                ShowLockedMessage();
                audioSource.PlayOneShot(lockedGateClip);
            }
        }
    }

    private void ShowLockedMessage()
    {
        if (lockedPrompt != null)
        {
            lockedPrompt.SetActive(true);
            hideMessageRoutine = StartCoroutine(HideLockedPromptAfterDelay(3f));
        }
    }

    private IEnumerator HideLockedPromptAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        lockedPrompt.SetActive(false);
        hideMessageRoutine = null;
    }
}