using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResultScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text resultRankText;
    [SerializeField] private TMP_Text resultScoreText;
    [SerializeField] private TMP_Text resultAccuracyText;
    [SerializeField] private TMP_Text perfectText;
    [SerializeField] private TMP_Text goodText;
    [SerializeField] private TMP_Text missText;
    [SerializeField] private TMP_Text maxComboText;
    [SerializeField] private Button retryButton;

    private void Awake()
    {
        retryButton.onClick.AddListener(Retry);
    }

    private void OnDestroy()
    {
        retryButton.onClick.RemoveListener(Retry);
    }

    public void Show(string rank, int score, float accuracy, int perfect, int good, int miss, int maxCombo)
    {
        resultRankText.text = rank;
        resultScoreText.text = score.ToString("D7", CultureInfo.InvariantCulture);
        resultAccuracyText.text = accuracy.ToString("F2", CultureInfo.InvariantCulture) + "%";
        perfectText.text = perfect.ToString();
        goodText.text = good.ToString();
        missText.text = miss.ToString();
        maxComboText.text = maxCombo.ToString();
        gameObject.SetActive(true);
    }

    private void Retry()
    {
        retryButton.interactable = false;
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }
}
