using UnityEngine;

public class levelcomplete : MonoBehaviour
{
    private bool hasBeenTriggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasBeenTriggered) return;

        if (collision.transform.root.CompareTag("Bacteria"))
        {
            Debug.Log("Level Complete Triggered");
            hasBeenTriggered = true; // Set flag to prevent retriggering

            // Access the GameManager through the Singleton instance
            if (GameManager1.Instance != null)
            {
                GameManager1.Instance.ShowLevelCompleteCanvas();
            }
            else
            {
                Debug.LogError("GameManager1 Instance is null! Make sure GameManager is in the scene.");
            }
        }
    }

    // Optional: Reset the trigger if you need to reuse this object
    public void ResetTrigger()
    {
        hasBeenTriggered = false;
    }
}