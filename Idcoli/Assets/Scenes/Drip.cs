using UnityEngine;

public class Drip : MonoBehaviour
{
    public float lifetime = 3f;

    private float timer;

    void OnEnable()
    {
        timer = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= lifetime)
        {
            DripPool.Instance.ReturnDrip(gameObject);
        }
    }
}
