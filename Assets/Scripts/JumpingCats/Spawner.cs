using UnityEngine;

// Place off the right edge of the screen. Use one for rocks and one for fish.
public class Spawner : MonoBehaviour
{
    public GameObject prefab;
    public float minInterval = 1.5f;
    public float maxInterval = 3f;

    [Header("Random height (fish can float at different heights)")]
    public float yOffsetMin = 0f;
    public float yOffsetMax = 0f;

    float timer;

    void Start()
    {
        timer = Random.Range(minInterval, maxInterval);
    }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Vector3 pos = transform.position + Vector3.up * Random.Range(yOffsetMin, yOffsetMax);
            Instantiate(prefab, pos, Quaternion.identity);
            timer = Random.Range(minInterval, maxInterval);
        }
    }
}
