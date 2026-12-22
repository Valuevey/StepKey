using UnityEngine;

public class NoteSpawner : MonoBehaviour
{
    [SerializeField] private Note notePrefab;
    [SerializeField] private JudgementManager judgementManager;
    [SerializeField] private SpriteRenderer[] receptors = new SpriteRenderer[5];
    [SerializeField, Min(0.01f)] private float spawnInterval = 0.5f;
    [SerializeField] private float spawnY = 5.5f;
    [SerializeField] private float spawnZ = 0f;
    [SerializeField] private Color[] laneColors =
    {
        new Color(1f, 0.35f, 0.65f, 1f),
        new Color(0.3f, 0.85f, 1f, 1f),
        new Color(1f, 0.9f, 0.25f, 1f),
        new Color(0.6f, 1f, 0.3f, 1f),
        new Color(0.75f, 0.5f, 1f, 1f)
    };

    private float elapsedTime;

    private void OnEnable()
    {
        elapsedTime = 0f;
    }

    private void Start()
    {
        if (notePrefab == null || judgementManager == null || receptors == null || receptors.Length != 5
            || laneColors == null || laneColors.Length != receptors.Length)
        {
            Debug.LogError("NoteSpawner에 Note 프리팹, JudgementManager, Receptor 5개와 레인 색상 5개를 설정해주세요.", this);
            enabled = false;
            return;
        }

        foreach (SpriteRenderer receptor in receptors)
        {
            if (receptor == null || receptor.sprite == null)
            {
                Debug.LogError("NoteSpawner의 Receptor 또는 Sprite 연결이 비어 있습니다.", this);
                enabled = false;
                return;
            }
        }
    }

    private void Update()
    {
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
        // 판정 틀의 이미지를 함께 복사해 중앙 레인에는 중앙 아이콘을 사용한다.
        note.Initialize(laneIndex, laneColors[laneIndex], receptors[laneIndex].sprite);
        judgementManager.RegisterNote(note);
    }
}
