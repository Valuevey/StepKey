using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class ScoreManager : MonoBehaviour
{
    [FormerlySerializedAs("scoreText")]
    [SerializeField] private TMP_Text scoreValueText;
    [SerializeField] private TMP_Text rankText;
    [SerializeField] private UnityEngine.UI.Image accuracyGauge;
    [SerializeField] private TMP_Text judgementText;
    [SerializeField] private TMP_Text comboText;
    [SerializeField] private NoteSpawner noteSpawner;
    [SerializeField] private ReceptorInput receptorInput;
    [SerializeField] private ResultScreen resultScreen;
    [SerializeField] private MusicManager musicManager;
    [SerializeField, Min(0f)] private float resultDelay = 1f;
    [SerializeField, Min(0)] private int perfectScore = 100;
    [SerializeField, Min(0)] private int goodScore = 50;
    [SerializeField, Min(0f)] private float judgementDisplayTime = 0.5f;
    [SerializeField] private Color perfectColor = new Color(0.4f, 0.8f, 1f, 1f);
    [SerializeField] private Color goodColor = new Color(1f, 0.9f, 0.25f, 1f);
    [SerializeField] private Color missColor = new Color(1f, 0.2f, 0.2f, 1f);
    [SerializeField, Range(0f, 100f)] private float sRankAccuracy = 95f;
    [SerializeField, Range(0f, 100f)] private float aRankAccuracy = 85f;
    [SerializeField, Range(0f, 100f)] private float bRankAccuracy = 75f;
    [SerializeField, Range(0f, 100f)] private float cRankAccuracy = 60f;

    private int score;
    private int combo;
    private int perfectCount;
    private int goodCount;
    private int missCount;
    private int maxCombo;
    private float judgementRemainingTime;
    private float resultRemainingTime;
    private bool roundFinished;
    private bool resultShown;

    public int Score => score;
    public int Combo => combo;
    public int JudgedNoteCount => perfectCount + goodCount + missCount;

    // 미처리 노트는 분모에 넣지 않고, Miss도 판정 완료 수에 포함한다.
    public float Accuracy => JudgedNoteCount == 0
        ? 0f
        : (perfectCount * 100f + goodCount * 50f) / JudgedNoteCount;

    public string Rank
    {
        get
        {
            if (JudgedNoteCount == 0) return "-";
            if (Accuracy >= sRankAccuracy) return "S";
            if (Accuracy >= aRankAccuracy) return "A";
            if (Accuracy >= bRankAccuracy) return "B";
            if (Accuracy >= cRankAccuracy) return "C";
            return "D";
        }
    }

    private void Awake()
    {
        if (scoreValueText == null || rankText == null || accuracyGauge == null
            || judgementText == null || comboText == null || noteSpawner == null
            || receptorInput == null || resultScreen == null)
        {
            Debug.LogError("ScoreManager의 HUD, NoteSpawner, ReceptorInput, ResultPanel 연결을 확인해주세요.", this);
            enabled = false;
            return;
        }

        score = 0;
        combo = 0;
        perfectCount = 0;
        goodCount = 0;
        missCount = 0;
        maxCombo = 0;
        UpdateHUD();
        judgementText.gameObject.SetActive(false);
        resultScreen.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        if (roundFinished && !resultShown)
        {
            resultRemainingTime -= Time.unscaledDeltaTime;
            if (resultRemainingTime <= 0f)
            {
                resultShown = true;
                receptorInput.enabled = false;
                resultScreen.Show(Rank, score, Accuracy, perfectCount, goodCount, missCount, maxCombo);
                musicManager?.StopMusic();
            }
        }

        if (!judgementText.gameObject.activeSelf)
        {
            return;
        }

        judgementRemainingTime -= Time.deltaTime;
        if (judgementRemainingTime <= 0f)
        {
            judgementText.gameObject.SetActive(false);
        }
    }

    public void ApplyJudgement(string result)
    {
        if (!enabled || roundFinished)
        {
            return;
        }

        switch (result)
        {
            case "Perfect":
                perfectCount++;
                score += perfectScore;
                combo++;
                judgementText.color = perfectColor;
                break;
            case "Good":
                goodCount++;
                score += goodScore;
                combo++;
                judgementText.color = goodColor;
                break;
            case "Miss":
                missCount++;
                combo = 0;
                judgementText.color = missColor;
                break;
            default:
                return;
        }

        maxCombo = Mathf.Max(maxCombo, combo);
        UpdateHUD();
        judgementText.text = result.ToUpperInvariant();
        judgementText.gameObject.SetActive(true);
        // 이전 타이머를 덮어써 가장 최근 판정부터 표시 시간을 다시 센다.
        judgementRemainingTime = judgementDisplayTime;

        // 생성이 끝난 뒤에도 마지막 노트가 판정될 때까지 기다린다.
        if (JudgedNoteCount >= noteSpawner.TotalNoteCount)
        {
            roundFinished = true;
            resultRemainingTime = resultDelay;
        }
    }

    private void UpdateHUD()
    {
        scoreValueText.text = score.ToString("D7");
        rankText.text = Rank;
        accuracyGauge.fillAmount = Accuracy / 100f;
        comboText.text = $"{combo} COMBO";
        comboText.gameObject.SetActive(combo > 0);
    }
}
