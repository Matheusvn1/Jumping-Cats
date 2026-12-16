using UnityEngine;

// Put on the Rock and Fish prefabs. Slides them towards the cat at the current game speed.
public class Mover : MonoBehaviour
{
    public float destroyX = -12f; // off the left edge of the screen

    void Update()
    {
        transform.position += Vector3.left * GameManager.Instance.CurrentSpeed * Time.deltaTime;
        if (transform.position.x < destroyX) Destroy(gameObject);
    }
}
