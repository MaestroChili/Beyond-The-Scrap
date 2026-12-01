using UnityEngine;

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
    [SerializeField] private AudioClip boilerOnClip;
    [SerializeField] private AudioClip boilerOffClip;
    [SerializeField] private AudioClip boilerRunningClip;

    // [SerializeField] private AudioSource audioSource;
    // [SerializeField] private AudioClip boilerOnClip;
    // [SerializeField] private AudioClip boilerOffClip;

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
                    audioSource.PlayOneShot(boilerOnClip);
                } else {
                    sr.sprite = coldSprite;
                    audioSource.PlayOneShot(boilerOffClip);
                }
            }
        }
    }
}
