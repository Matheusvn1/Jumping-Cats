using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    public float speedMultiplier = 0.5f;
    float width;

    void Start()
    {
        width = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void Update()
    {
        transform.position += Vector3.left * GameManager.Instance.CurrentSpeed * speedMultiplier * Time.deltaTime;
        if (transform.position.x <= -width)
            transform.position += Vector3.right * width * 2f;
    }
}
