using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Note : MonoBehaviour
{
    [SerializeField, Min(0f)] private float noteSpeed = 6f;
    [SerializeField, Range(0, 4)] private int laneIndex;

    private SpriteRenderer noteRenderer;

    public int LaneIndex => laneIndex;

    private void Awake()
    {
        noteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // 화살표가 어느 방향을 향해도 화면 아래쪽으로 이동한다.
        transform.position += Vector3.down * noteSpeed * Time.deltaTime;
    }

    public void Initialize(int laneIndex, Color color, Sprite sprite)
    {
        this.laneIndex = laneIndex;
        noteRenderer.color = color;
        noteRenderer.sprite = sprite;
    }
}
