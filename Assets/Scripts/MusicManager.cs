using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioClip bgmClip;
    [SerializeField, Min(1f)] private float bpm = 162f;
    [SerializeField] private float songOffset;
    [SerializeField, Min(0f)] private float startDelay = 2f;

    private AudioSource audioSource;
    private double scheduledStart;
    private double stoppedPosition;

    public float Bpm => bpm;
    public bool IsTimelineRunning { get; private set; }

    // 시작 전에는 음수 시간으로 준비 구간을 나타낸다. 양수 오프셋은 노트 기준 시간을 늦춘다.
    public double SongPosition => IsTimelineRunning
        ? AudioSettings.dspTime - scheduledStart - songOffset
        : stoppedPosition;

    public bool IsPlaying => IsTimelineRunning && AudioSettings.dspTime >= scheduledStart && audioSource.isPlaying;

    public void SetBpm(float chartBpm)
    {
        bpm = chartBpm;
    }

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        // 음원이 없어도 채보를 실행하고, 음원이 먼저 끝나도 남은 노트를 처리한다.
        scheduledStart = AudioSettings.dspTime + startDelay;
        IsTimelineRunning = true;
        if (bgmClip != null)
        {
            audioSource.clip = bgmClip;
            audioSource.PlayScheduled(scheduledStart);
        }
    }

    public void StopMusic()
    {
        if (!IsTimelineRunning)
        {
            return;
        }

        // 예약 대기 중에도 Stop을 호출하면 아직 시작하지 않은 재생을 취소한다.
        stoppedPosition = SongPosition;
        IsTimelineRunning = false;
        audioSource.Stop();
    }

    private void OnDisable()
    {
        StopMusic();
    }
}
