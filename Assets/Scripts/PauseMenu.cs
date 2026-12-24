using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DefaultExecutionOrder(-200)]
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private MusicManager musicManager;
    [SerializeField] private ReceptorInput receptorInput;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button[] presetButtons;
    [SerializeField] private Color selectedColor = new Color32(110, 225, 255, 255);
    [SerializeField] private Color unselectedColor = new Color32(24, 44, 63, 255);

    private bool paused;
    private bool restoreReceptorInput;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (!Application.isFocused || keyboard == null || !keyboard.escapeKey.wasPressedThisFrame
            || resultPanel.activeInHierarchy)
        {
            return;
        }

        if (settingsPanel.activeSelf)
        {
            Back();
        }
        else if (paused)
        {
            Resume();
        }
        else
        {
            paused = true;
            restoreReceptorInput = receptorInput.enabled;
            receptorInput.enabled = false;
            Time.timeScale = 0f;
            musicManager.PauseMusic();
            ShowPanel(pausePanel);
        }
    }

    public void Resume()
    {
        if (!paused)
        {
            return;
        }

        ShowPanel(null);
        musicManager.ResumeMusic();
        Time.timeScale = 1f;
        receptorInput.enabled = restoreReceptorInput;
        paused = false;
    }

    public void Restart()
    {
        if (!paused)
        {
            return;
        }

        LeaveRound();
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }

    public void OpenSettings()
    {
        if (paused)
        {
            RefreshPresetButtons();
            ShowPanel(settingsPanel);
        }
    }

    public void SelectPreset(int index)
    {
        if (paused && settingsPanel.activeSelf)
        {
            receptorInput.SetPreset((ReceptorInput.KeyPreset)index);
            RefreshPresetButtons();
        }
    }

    public void Back()
    {
        if (paused)
        {
            ShowPanel(pausePanel);
        }
    }

    public void Quit()
    {
        if (!paused)
        {
            return;
        }

        LeaveRound();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void ShowPanel(GameObject panel)
    {
        // 숨겨진 메뉴의 버튼에 이전 선택이 남지 않게 한다.
        EventSystem.current?.SetSelectedGameObject(null);
        pausePanel.SetActive(panel == pausePanel);
        settingsPanel.SetActive(panel == settingsPanel);
    }

    private void RefreshPresetButtons()
    {
        for (int i = 0; i < presetButtons.Length; i++)
        {
            bool selected = i == (int)receptorInput.CurrentPreset;
            Button button = presetButtons[i];
            button.image.color = selected ? selectedColor : unselectedColor;
            button.GetComponentInChildren<TMP_Text>(true).color = selected ? unselectedColor : Color.white;
        }
    }

    private void LeaveRound()
    {
        paused = false;
        ShowPanel(null);
        Time.timeScale = 1f;
        musicManager.StopMusic();
    }

    private void OnDestroy()
    {
        if (paused)
        {
            Time.timeScale = 1f;
        }
    }
}
