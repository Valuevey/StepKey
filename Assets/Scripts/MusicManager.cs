using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioClip bgmClip;
    [SerializeField, Min(1f)] private float bpm = 162f;
    [SerializeField] private float songOffset;
    [SerializeField, Min(0f)] private float startDelay = 2f;

    private AudioSource audioSource;
    private double dspSongStartTime;
    private double pausedAtDspTime;
    private double stoppedPosition;

    public float Bpm => bpm;
    public bool IsTimelineRunning { get; private set; }
    public bool IsPaused { get; private set; }

    // 시작 전에는 음수 시간으로 준비 구간을 나타낸다. 양수 오프셋은 노트 기준 시간을 늦춘다.
    public double SongPosition => IsTimelineRunning
        ? (IsPaused ? pausedAtDspTime : AudioSettings.dspTime) - dspSongStartTime - songOffset
        : stoppedPosition;

    public bool IsPlaying => IsTimelineRunning && !IsPaused
        && AudioSettings.dspTime >= dspSongStartTime && audioSource.isPlaying;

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
        dspSongStartTime = AudioSettings.dspTime + startDelay;
        IsTimelineRunning = true;
        if (bgmClip != null)
        {
            audioSource.clip = bgmClip;
            audioSource.PlayScheduled(dspSongStartTime);
        }
    }

    public void PauseMusic()
    {
        if (!IsTimelineRunning || IsPaused)
        {
            return;
        }

        pausedAtDspTime = AudioSettings.dspTime;
        IsPaused = true;
        audioSource.Pause();

        // 시작 전 예약은 취소하고 재개 시 남은 대기 시간만큼 다시 예약한다.
        if (bgmClip != null && pausedAtDspTime < dspSongStartTime)
        {
            audioSource.Stop();
        }
    }

    public void ResumeMusic()
    {
        if (!IsPaused)
        {
            return;
        }

        bool wasWaitingForStart = pausedAtDspTime < dspSongStartTime;
        dspSongStartTime += AudioSettings.dspTime - pausedAtDspTime;
        IsPaused = false;

        if (bgmClip != null && wasWaitingForStart)
        {
            audioSource.PlayScheduled(dspSongStartTime);
        }
        else
        {
            audioSource.UnPause();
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
        IsPaused = false;
        audioSource.Stop();
    }

    private void OnDisable()
    {
        StopMusic();
    }
}
