using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[DefaultExecutionOrder(-100)]
public class Note : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float noteSpeed = 6f;
    [SerializeField, Range(0, 4)] private int laneIndex;

    private MusicManager musicManager;
    private double targetTime;
    private float judgementY;

    public int LaneIndex => laneIndex;

    public float NoteSpeed => noteSpeed;

    private void Update()
    {
        if (musicManager == null || !musicManager.IsTimelineRunning || musicManager.IsPaused)
        {
            return;
        }

        UpdatePosition();
    }

    private void UpdatePosition()
    {
        // 프레임마다 음악 시각으로 위치를 다시 계산해 오차가 누적되지 않게 한다.
        Vector3 position = transform.position;
        position.y = judgementY + (float)((targetTime - musicManager.SongPosition) * noteSpeed);
        transform.position = position;
    }

    public void Initialize(int laneIndex, Sprite sprite, double targetTime, MusicManager musicManager, float judgementY)
    {
        this.laneIndex = laneIndex;
        this.targetTime = targetTime;
        this.musicManager = musicManager;
        this.judgementY = judgementY;
        SpriteRenderer noteRenderer = GetComponent<SpriteRenderer>();
        noteRenderer.color = Color.white;
        noteRenderer.sprite = sprite;
        UpdatePosition();
    }
}
