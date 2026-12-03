
using UnityEngine;

public class FuseboxInteraction : MonoBehaviour
{
    [SerializeField] private GameObject interactPrompt;
    [SerializeField] private GameObject fuseboxPopup;
    [SerializeField] private Trapdoor trapdoor;
    [SerializeField] private FuseboxPuzzle fuseboxPuzzle;
    private bool playerInRange = false;
    private RobotController playerController;

    void Start()
    {
        interactPrompt.SetActive(false);
        fuseboxPopup.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            bool openPopup = !fuseboxPopup.activeSelf;

            if (!openPopup)
            {
                if (fuseboxPuzzle.IsCompleted)
                {
                    // Debug.Log("open command");
                    trapdoor.Open();
                }
                else
                {
                    fuseboxPuzzle.ResetPuzzleState();
                }
            }

            fuseboxPopup.SetActive(openPopup);
            interactPrompt.SetActive(!openPopup);

            if (playerController != null)
            {
                playerController.movementEnabled = !openPopup;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerController = other.GetComponentInParent<RobotController>();

            playerInRange = true;
            interactPrompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            interactPrompt.SetActive(false);

            if (playerController != null)
            {
                playerController.movementEnabled = true;
                playerController = null;
            }

            if (!fuseboxPuzzle.IsCompleted)
            {
                fuseboxPuzzle.ResetPuzzleState();
            }
            fuseboxPopup.SetActive(false);
        }
    }
}
