using System;
using UnityEngine;

[DefaultExecutionOrder(-90)]
public class NoteSpawner : MonoBehaviour
{
    [SerializeField] private Note notePrefab;
    [SerializeField] private JudgementManager judgementManager;
    [SerializeField] private MusicManager musicManager;
    [SerializeField] private TextAsset chartFile;
    [SerializeField] private SpriteRenderer[] receptors = new SpriteRenderer[5];
    [SerializeField] private float spawnY = 5.5f;
    [SerializeField] private float spawnZ = 0f;
    [SerializeField] private Sprite[] laneSprites = new Sprite[5];

    private NoteData[] chartNotes;
    private int totalNoteCount;
    private int nextNoteIndex;
    private double secondsPerBeat;
    private double travelTime;

    public int TotalNoteCount => totalNoteCount;

    private void Awake()
    {
        if (notePrefab == null || judgementManager == null || musicManager == null || chartFile == null
            || receptors == null || receptors.Length != 5
            || laneSprites == null || laneSprites.Length != receptors.Length)
        {
            Debug.LogError("NoteSpawner의 채보, 관리자, 노트 프리팹, Receptor와 Sprite 연결을 확인해주세요.", this);
            enabled = false;
            return;
        }

        if (notePrefab.NoteSpeed <= 0f || spawnY <= judgementManager.JudgementY)
        {
            Debug.LogError("노트 속도는 양수이고 생성 높이는 판정 높이보다 높아야 합니다.", this);
            enabled = false;
            return;
        }

        ChartData chart;
        try
        {
            chart = JsonUtility.FromJson<ChartData>(chartFile.text);
        }
        catch (ArgumentException exception)
        {
            Debug.LogError($"채보 JSON을 읽을 수 없습니다. {exception.Message}", this);
            enabled = false;
            return;
        }

        if (chart == null || !float.IsFinite(chart.bpm) || chart.bpm <= 0f
            || chart.notes == null || chart.notes.Length == 0
            || Array.Exists(chart.notes, note => note == null || !float.IsFinite(note.beat)
                || note.beat < 0f || note.lane < 0 || note.lane >= receptors.Length))
        {
            Debug.LogError("채보에 유효한 BPM, 박자와 0~4번 레인이 필요합니다.", this);
            enabled = false;
            return;
        }

        chartNotes = chart.notes;
        Array.Sort(chartNotes, (left, right) => left.beat.CompareTo(right.beat));
        totalNoteCount = chartNotes.Length;
        musicManager.SetBpm(chart.bpm);
        secondsPerBeat = 60.0 / musicManager.Bpm;
        travelTime = ((double)spawnY - judgementManager.JudgementY) / notePrefab.NoteSpeed;

        for (int i = 0; i < receptors.Length; i++)
        {
            if (receptors[i] == null || laneSprites[i] == null)
            {
                Debug.LogError("NoteSpawner의 Receptor 또는 노트 Sprite 연결이 비어 있습니다.", this);
                enabled = false;
                return;
            }
        }
    }

    private void Update()
    {
        if (!musicManager.IsTimelineRunning || musicManager.IsPaused)
        {
            return;
        }

        double songPosition = musicManager.SongPosition;
        // 동시치기와 느린 프레임에도 생성 시각을 지난 노트를 한 번에 처리한다.
        while (nextNoteIndex < totalNoteCount)
        {
            NoteData entry = chartNotes[nextNoteIndex];
            double targetTime = entry.beat * secondsPerBeat;
            if (songPosition < targetTime - travelTime)
            {
                break;
            }

            SpawnNote(entry.lane, targetTime);
            nextNoteIndex++;
        }
    }

    private void SpawnNote(int laneIndex, double targetTime)
    {
        Transform receptor = receptors[laneIndex].transform;
        Vector3 spawnPosition = new Vector3(receptor.position.x, spawnY, spawnZ);
        Note note = Instantiate(notePrefab, spawnPosition, receptor.rotation);
        note.Initialize(laneIndex, laneSprites[laneIndex], targetTime, musicManager, judgementManager.JudgementY);
        judgementManager.RegisterNote(note);
    }
}
