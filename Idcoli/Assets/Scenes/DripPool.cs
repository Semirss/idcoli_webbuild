using UnityEngine;
using System.Collections.Generic;

public class DripPool : MonoBehaviour
{
    public static DripPool Instance { get; private set; }

    public GameObject dripPrefab;
    public int poolSize = 30;

    private Queue<GameObject> pool = new Queue<GameObject>();
    private bool isInitialized = false;

    void Awake()
    {
        // Ensure only one instance exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Optional: Keep pool alive between scenes
        // DontDestroyOnLoad(gameObject);

        Debug.Log("DripPool Awake called");
    }

    void Start()
    {
        InitializePool();
    }

    void InitializePool()
    {
        if (isInitialized) return;

        if (dripPrefab == null)
        {
            Debug.LogError("DripPrefab is not assigned in DripPool!");
            return;
        }

        Debug.Log($"Initializing drip pool with size: {poolSize}");

        for (int i = 0; i < poolSize; i++)
        {
            GameObject drip = Instantiate(dripPrefab);
            drip.name = $"Drip_{i}";
            drip.SetActive(false);

            // Optional: parent them to keep hierarchy clean
            drip.transform.SetParent(transform);

            pool.Enqueue(drip);
        }

        isInitialized = true;
        Debug.Log("DripPool initialized successfully");
    }

    public GameObject GetDrip()
    {
        // Lazy initialization if needed
        if (!isInitialized)
        {
            if (dripPrefab == null)
            {
                Debug.LogError("Cannot get drip: dripPrefab is not assigned!");
                return null;
            }
            InitializePool();
        }

        // Check if pool is empty
        if (pool.Count == 0)
        {
            Debug.LogWarning("Drip pool empty, creating extra drip");
            GameObject extra = Instantiate(dripPrefab);
            extra.name = "Drip_Extra";
            extra.SetActive(false);
            pool.Enqueue(extra);
        }

        GameObject obj = pool.Dequeue();
        obj.SetActive(true);
        return obj;
    }

    public void ReturnDrip(GameObject obj)
    {
        if (obj == null) return;

        obj.SetActive(false);
        pool.Enqueue(obj);
    }

    // Optional: For debugging
    void OnEnable()
    {
        Debug.Log("DripPool enabled");
    }

    void OnDisable()
    {
        Debug.Log("DripPool disabled");
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Debug.Log("DripPool destroyed");
            Instance = null;
        }
    }
}