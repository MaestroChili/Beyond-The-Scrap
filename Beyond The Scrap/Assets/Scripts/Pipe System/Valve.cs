using UnityEngine;

public class Valve : HeatItem
{

    [SerializeField]
    private HeatItem source;
    [SerializeField]
    private bool turnedOn = false;
    public GameObject prompt;

    [SerializeField]
    private TriggerDetector triggerDetector;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip valveOnClip;
    [SerializeField] private AudioClip valveOffClip;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
        prompt.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (source.hot && turnedOn) {
            HeatOn();
        } else {
            HeatOff();
        }
        ControlTemperature();
        UpdateColor();

        prompt.SetActive(triggerDetector.playerInRange);

        if (triggerDetector.playerInRange) {
            // display the interaction menu
            if (Input.GetKeyDown(KeyCode.E))
            {
                ToggleValve();
                if (turnedOn) {
                    audioSource.PlayOneShot(valveOnClip);
                } else if (!turnedOn) {
                    audioSource.PlayOneShot(valveOffClip);
                }
            }
        }
    }

    public void ToggleValve() {
        turnedOn = !turnedOn;
    }
}
