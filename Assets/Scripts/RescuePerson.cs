
using UnityEngine;

public class RescuePerson : MonoBehaviour
{
    [Header("Configuracion del rescate")]
    [SerializeField] private int rescuePoints = 50;
    [SerializeField] private ScoreManager scoreManager;

    [Header("Interaccion")]
    [SerializeField] private GameObject interactionPrompt;

    private bool playerNearby = false;
    private bool rescued = false;

    void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }

    void Update()
    {
        if (playerNearby && !rescued &&
            Input.GetKeyDown(KeyCode.E))
        {
            Rescue();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !rescued)
        {
            playerNearby = true;

            if (interactionPrompt != null)
                interactionPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);
        }
    }

    private void Rescue()
    {
        if (rescued) return;

        rescued = true;

        scoreManager.AddPoints(rescuePoints);

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        Debug.Log(gameObject.name + " ha sido rescatado.");
    }
}
