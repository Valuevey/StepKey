using UnityEngine;

public class NoteSpawner : MonoBehaviour
{
    [SerializeField] private Note notePrefab;
    [SerializeField] private JudgementManager judgementManager;
    [SerializeField] private SpriteRenderer[] receptors = new SpriteRenderer[5];
    [SerializeField, Min(0.01f)] private float spawnInterval = 0.5f;
    [SerializeField, Min(1)] private int totalNoteCount = 20;
    [SerializeField] private float spawnY = 5.5f;
    [SerializeField] private float spawnZ = 0f;
    [SerializeField] private Sprite[] laneSprites = new Sprite[5];

    private float elapsedTime;
    private int spawnedNoteCount;

    public int TotalNoteCount => Mathf.Max(1, totalNoteCount);

    private void OnEnable()
    {
        elapsedTime = 0f;
    }

    private void Start()
    {
        if (notePrefab == null || judgementManager == null || receptors == null || receptors.Length != 5
            || laneSprites == null || laneSprites.Length != receptors.Length)
        {
            Debug.LogError("NoteSpawner에 Note 프리팹, JudgementManager, Receptor 5개와 노트 Sprite 5개를 연결해주세요.", this);
            enabled = false;
            return;
        }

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
        if (spawnedNoteCount >= TotalNoteCount)
        {
            return;
        }

        elapsedTime += Time.deltaTime;
        float interval = Mathf.Max(0.01f, spawnInterval);

        if (elapsedTime >= interval)
        {
            elapsedTime -= interval;
            SpawnNote();
        }
    }

    private void SpawnNote()
    {
        // 정수 Random.Range의 마지막 값은 포함되지 않아 0~4가 선택된다.
        int laneIndex = Random.Range(0, receptors.Length);
        Transform receptor = receptors[laneIndex].transform;
        Vector3 spawnPosition = new Vector3(receptor.position.x, spawnY, spawnZ);
        Note note = Instantiate(notePrefab, spawnPosition, receptor.rotation);
        note.Initialize(laneIndex, laneSprites[laneIndex]);
        judgementManager.RegisterNote(note);
        spawnedNoteCount++;
    }
}
