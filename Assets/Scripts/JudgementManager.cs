using System.Collections.Generic;
using UnityEngine;

public class JudgementManager : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private HitEffect hitEffectPrefab;
    [SerializeField] private SpriteRenderer[] receptors = new SpriteRenderer[5];
    [SerializeField] private float hitEffectZ = -0.2f;
    [SerializeField] private float judgementY = -3.5f;
    [SerializeField, Min(0f)] private float perfectRange = 0.35f;
    [SerializeField, Min(0f)] private float goodRange = 0.8f;

    private readonly List<Note> activeNotes = new List<Note>();

    public float JudgementY => judgementY;

    private void Start()
    {
        if (scoreManager == null)
        {
            Debug.LogError("JudgementManager에 ScoreManager를 연결해주세요.", this);
            enabled = false;
        }
    }

    private void OnValidate()
    {
        perfectRange = Mathf.Max(0f, perfectRange);
        goodRange = Mathf.Max(perfectRange, goodRange);
    }

    public void RegisterNote(Note note)
    {
        activeNotes.Add(note);
    }

    public void JudgeLane(int laneIndex)
    {
        int closestIndex = -1;
        float closestDistance = float.PositiveInfinity;

        for (int i = 0; i < activeNotes.Count; i++)
        {
            Note note = activeNotes[i];
            if (note == null || note.LaneIndex != laneIndex)
            {
                continue;
            }

            // 이미 지나친 노트는 Miss 처리에 맡기고 다음 노트를 검사한다.
            if (note.transform.position.y < judgementY - goodRange)
            {
                continue;
            }

            float distance = Mathf.Abs(note.transform.position.y - judgementY);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        if (closestIndex < 0 || closestDistance > goodRange)
        {
            return;
        }

        ResolveNote(closestIndex, closestDistance <= perfectRange ? "Perfect" : "Good");
    }

    private void LateUpdate()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        // 노트 이동과 이번 프레임의 입력 처리가 끝난 뒤 놓친 노트를 검사한다.
        for (int i = activeNotes.Count - 1; i >= 0; i--)
        {
            Note note = activeNotes[i];
            if (note == null)
            {
                activeNotes.RemoveAt(i);
                continue;
            }

            if (note.transform.position.y < judgementY - goodRange)
            {
                ResolveNote(i, "Miss");
            }
        }
    }

    private void ResolveNote(int index, string result)
    {
        Note note = activeNotes[index];
        int laneIndex = note.LaneIndex;
        // Destroy는 프레임 끝에 완료되므로 목록에서 먼저 빼 중복 판정을 막는다.
        activeNotes.RemoveAt(index);
        Debug.Log(result);
        scoreManager.ApplyJudgement(result);
        Destroy(note.gameObject);

        ShowHitEffect(laneIndex, result);
    }

    private void ShowHitEffect(int laneIndex, string result)
    {
        bool isPerfect = result == "Perfect";
        if (!isPerfect && result != "Good")
        {
            return;
        }

        if (hitEffectPrefab == null || receptors == null
            || laneIndex < 0 || laneIndex >= receptors.Length || receptors[laneIndex] == null)
        {
            return;
        }

        SpriteRenderer receptor = receptors[laneIndex];
        Vector3 position = receptor.transform.position;
        position.z = hitEffectZ;
        HitEffect effect = Instantiate(hitEffectPrefab, position, receptor.transform.rotation);
        effect.Initialize(receptor.sprite, isPerfect);
    }
}
