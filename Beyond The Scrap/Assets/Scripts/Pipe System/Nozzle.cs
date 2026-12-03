using System.Collections;
using UnityEngine;

public class Nozzle : HeatItem
{
    [SerializeField]
    private HeatItem source;
    private Collider2D steamCollider;
    public ParticleSystem ps;

    [SerializeField] private float launchForce = 20f;

    [SerializeField] private TriggerDetector triggerDetector;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip launchSfx;
    [SerializeField] private float maxVolume = 1f;
    [SerializeField] private float fadeSpeed = 5f;


    void Start() {
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
        steamCollider = GetComponentInChildren<Collider2D>();
        steamCollider.enabled = false;

        if (audioSource != null)
        {
            audioSource.volume = 0f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (source.hot) {
            HeatOn();
        } else {
            HeatOff();
        }
        ControlTemperature();
        UpdateColor();
        ControlSteam();
    }

    public void ControlSteam() {
        if (source.heat >= 50f) {
            steamCollider.enabled = true;
            if (!ps.isPlaying) {
                ps.Play();
            }
            if (audioSource != null)
            {
                if (!audioSource.isPlaying)
                {
                    audioSource.Play();
                }

                audioSource.volume = Mathf.MoveTowards(
                    audioSource.volume,
                    maxVolume,
                    fadeSpeed * Time.deltaTime
                );
            }
        } else {
            steamCollider.enabled = false;
            if (ps.isPlaying) {
                ps.Stop();
            }
            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.volume = Mathf.MoveTowards(
                    audioSource.volume,
                    0f,
                    fadeSpeed * Time.deltaTime
                );

                if (audioSource.volume <= 0.001f)
                {
                    audioSource.Stop();
                }
            }
        }
    }

    public void LaunchObject()
    {
        Vector2 launchDirection = steamCollider.transform.up;
        if (triggerDetector.triggeringObject != null)
        {
            Rigidbody2D rb = triggerDetector.triggeringObject.rb;
            rb.linearVelocity = launchDirection * launchForce;
        }

        if (triggerDetector.triggeringRobot != null)
        {
            RobotController robot = triggerDetector.triggeringRobot;
            robot.velocity = launchDirection * launchForce;
            robot.SwitchState(new Jumping(robot));
        }
        audioSource.PlayOneShot(launchSfx);
    }
}
