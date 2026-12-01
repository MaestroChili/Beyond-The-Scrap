using UnityEngine;

public class RollingSound : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Collider2D gearCollider;
    [SerializeField] private AudioSource rollingAudio;
    [SerializeField] private LayerMask groundLayer;

    [SerializeField] private float minimumSpeed = 0.1f;

    void Update()
    {
        bool touchingGround = gearCollider.IsTouchingLayers(groundLayer);

        bool isMoving = rb.linearVelocity.magnitude > minimumSpeed;

        if (touchingGround && isMoving)
        {
            if (!rollingAudio.isPlaying)
            {
                rollingAudio.Play();
            }
        }
        else
        {
            if (rollingAudio.isPlaying)
            {
                rollingAudio.Stop();
            }
        }
    }
}