using UnityEngine;
using UnityEngine.InputSystem;

public class ReceptorInput : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] receptors = new SpriteRenderer[5];
    [SerializeField] private JudgementManager judgementManager;
    [SerializeField] private Color pressedColor = Color.white;
    [SerializeField, Min(0.01f)] private float pressedScale = 1.15f;

    private static readonly Key[] PrimaryKeys =
    {
        Key.LeftArrow, Key.DownArrow, Key.Space, Key.UpArrow, Key.RightArrow
    };

    private static readonly Key[] AlternateKeys =
    {
        Key.A, Key.S, Key.Space, Key.W, Key.D
    };

    private Color[] originalColors;
    private Vector3[] originalScales;

    private void Awake()
    {
        if (judgementManager == null)
        {
            Debug.LogError("ReceptorInput에 JudgementManager를 연결해주세요.", this);
            enabled = false;
            return;
        }

        if (receptors == null || receptors.Length != PrimaryKeys.Length)
        {
            Debug.LogError("ReceptorInput에 Receptor 5개를 순서대로 연결해주세요.", this);
            enabled = false;
            return;
        }

        foreach (SpriteRenderer receptor in receptors)
        {
            if (receptor == null)
            {
                Debug.LogError("ReceptorInput의 Receptor 연결이 비어 있습니다.", this);
                enabled = false;
                return;
            }
        }

        originalColors = new Color[receptors.Length];
        originalScales = new Vector3[receptors.Length];

        for (int i = 0; i < receptors.Length; i++)
        {
            // 원래 설정을 저장해 키를 뗄 때 정확히 복원한다.
            originalColors[i] = receptors[i].color;
            originalScales[i] = receptors[i].transform.localScale;
        }
    }

    private void Update()
    {
        Keyboard keyboard = Application.isFocused ? Keyboard.current : null;

        for (int i = 0; i < receptors.Length; i++)
        {
            // 레인에 연결된 키 중 하나라도 누르면 반응한다. 중앙은 Space만 사용한다.
            bool isPressed = keyboard != null
                && (keyboard[PrimaryKeys[i]].isPressed || keyboard[AlternateKeys[i]].isPressed);
            receptors[i].color = isPressed ? pressedColor : originalColors[i];
            receptors[i].transform.localScale = isPressed
                ? originalScales[i] * pressedScale
                : originalScales[i];

            // 길게 누르는 동안에는 반복 판정하지 않고 새로 누른 순간만 전달한다.
            bool wasPressed = keyboard != null
                && (keyboard[PrimaryKeys[i]].wasPressedThisFrame || keyboard[AlternateKeys[i]].wasPressedThisFrame);
            if (wasPressed)
            {
                judgementManager.JudgeLane(i);
            }
        }
    }

    private void OnDisable()
    {
        if (originalColors == null)
        {
            return;
        }

        // 입력 처리를 끄거나 Play 모드를 끝낼 때 밝아진 상태가 남지 않게 한다.
        for (int i = 0; i < receptors.Length; i++)
        {
            if (receptors[i] != null)
            {
                receptors[i].color = originalColors[i];
                receptors[i].transform.localScale = originalScales[i];
            }
        }
    }
}
