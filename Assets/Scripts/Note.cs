using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Note : MonoBehaviour
{
    [SerializeField, Min(0f)] private float noteSpeed = 6f;
    [SerializeField] private float destroyY = -6f;

    private SpriteRenderer noteRenderer;

    private void Awake()
    {
        noteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // 화살표가 어느 방향을 향해도 화면 아래쪽으로 이동한다.
        transform.position += Vector3.down * noteSpeed * Time.deltaTime;

        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    public void SetColor(Color color)
    {
        noteRenderer.color = color;
    }
}
