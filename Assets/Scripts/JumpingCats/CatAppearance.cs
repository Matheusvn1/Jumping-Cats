using UnityEngine;
[RequireComponent(typeof(SpriteRenderer))]
public class CatAppearance : MonoBehaviour
{
    [System.Serializable]
    public class CatFrames
    {
        public string name;
        public Sprite[] runFrames;
    }

    public CatFrames[] cats;
    public float framesPerSecond = 8f;

    SpriteRenderer sr;
    Sprite[] frames;
    float timer;
    int frame;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        int chosen = MainMenu.SelectedCat;
        if (chosen < 0 || chosen >= cats.Length) chosen = 0;
        frames = cats[chosen].runFrames;

        if (frames != null && frames.Length > 0) sr.sprite = frames[0];
    }

    void Update()
    {
        if (frames == null || frames.Length < 2) return;

        timer += Time.deltaTime;
        if (timer >= 1f / framesPerSecond)
        {
            timer = 0f;
            frame = (frame + 1) % frames.Length;
            sr.sprite = frames[frame];
        }
    }
}
