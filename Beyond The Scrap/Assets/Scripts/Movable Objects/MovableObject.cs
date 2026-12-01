using UnityEngine;

public class MovableObject : MonoBehaviour
{
    [SerializeField] private TriggerDetector triggerDetector;
    [SerializeField] private GameObject prompt;
    public Rigidbody2D rb;

    private void Start() {
        rb = GetComponent<Rigidbody2D>();
        prompt.SetActive(false);
    }

    void Update()
    {
        prompt.SetActive(triggerDetector.playerInRange);

        if (triggerDetector.playerInRange) {
            // display the interaction menu
            if (Input.GetKeyDown(KeyCode.E))
            {
                push();
            }
        }
    }

    public void push() {
        //RobotController robot = triggerDetector.triggeringRobot.GetComponent<RobotController>();
        // get the robots facing direction?
        // give the ball horizontal velocity in the direction the robot is facing.
        RobotController robot = triggerDetector.triggeringRobot;
        if (robot == null) return;

        float direction = robot.sr.flipX ? -1f : 1f;
        rb.linearVelocity = new Vector2(direction * robot.jumpForce, rb.linearVelocity.y);
    }
}
