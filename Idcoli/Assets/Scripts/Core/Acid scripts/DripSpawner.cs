using UnityEngine;

public class DripSpawner : MonoBehaviour
{
    public float dripInterval = 1.5f;
    private float timer;

    void Start()
    {
        // Check if DripPool exists at start
        if (DripPool.Instance == null)
        {
            Debug.LogError("DripPool not found in scene! Make sure a GameObject with DripPool script exists.");
            enabled = false; // Disable this script
        }
    }

    void Update()
    {
        // Double-check instance
        if (DripPool.Instance == null)
        {
            // Try to find it once more
            DripPool pool = FindObjectOfType<DripPool>();
            if (pool == null)
            {
                Debug.LogError("DripPool still not found. Spawner disabled.");
                enabled = false;
                return;
            }
        }

        timer += Time.deltaTime;
        if (timer >= dripInterval)
        {
            SpawnDrip();
            timer = 0f;
        }
    }

    void SpawnDrip()
    {
        GameObject drip = DripPool.Instance.GetDrip();
        if (drip != null)
        {
            drip.transform.position = transform.position;
            drip.transform.rotation = Quaternion.identity;
        }
        else
        {
            Debug.LogWarning("Failed to get drip from pool");
        }
    }

    // Optional: Visualize spawn point in editor
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.1f);
        Gizmos.DrawIcon(transform.position, "drip_icon.png", true);
    }
}