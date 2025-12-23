using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    public float scrollSpeed = 2f;
    private float height;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        height = GetComponent<SpriteRenderer>().bounds.size.y;
    }

    // Update is called once per frame
    void Update()
    {
        // Cuộn xuống
        transform.Translate(Vector3.down * scrollSpeed * Time.deltaTime);

        // Nếu đi quá màn hình thì nhảy lên trên
        if (transform.position.y <= -height)
        {
            transform.position += new Vector3(0, height * 2f, 0);
        }
    }
}
