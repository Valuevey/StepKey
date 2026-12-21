using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text judgementText;
    [SerializeField] private TMP_Text comboText;
    [SerializeField, Min(0)] private int perfectScore = 100;
    [SerializeField, Min(0)] private int goodScore = 50;
    [SerializeField, Min(0f)] private float judgementDisplayTime = 0.5f;
    [SerializeField] private Color perfectColor = new Color(0.4f, 0.8f, 1f, 1f);
    [SerializeField] private Color goodColor = new Color(1f, 0.9f, 0.25f, 1f);
    [SerializeField] private Color missColor = new Color(1f, 0.2f, 0.2f, 1f);

    private int score;
    private int combo;
    private float judgementRemainingTime;

    public int Score => score;
    public int Combo => combo;

    private void Awake()
    {
        if (scoreText == null || judgementText == null || comboText == null)
        {
            Debug.LogError("ScoreManager에 ScoreText, JudgementText, ComboText를 연결해주세요.", this);
            enabled = false;
            return;
        }

        score = 0;
        combo = 0;
        UpdateScoreAndCombo();
        judgementText.gameObject.SetActive(false);
    }

    private void Update()
    {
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
        switch (result)
        {
            case "Perfect":
                score += perfectScore;
                combo++;
                judgementText.color = perfectColor;
                break;
            case "Good":
                score += goodScore;
                combo++;
                judgementText.color = goodColor;
                break;
            case "Miss":
                combo = 0;
                judgementText.color = missColor;
                break;
            default:
                return;
        }

        UpdateScoreAndCombo();
        judgementText.text = result.ToUpperInvariant();
        judgementText.gameObject.SetActive(true);
        // 이전 타이머를 덮어써 가장 최근 판정부터 표시 시간을 다시 센다.
        judgementRemainingTime = judgementDisplayTime;
    }

    private void UpdateScoreAndCombo()
    {
        scoreText.text = $"SCORE : {score}";
        comboText.text = $"{combo} COMBO";
        comboText.gameObject.SetActive(combo > 0);
    }
}
