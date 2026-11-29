
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class GazeButtonClick : MonoBehaviour
{
    [SerializeField]
    private float dwellTime = 1.5f;

    private Button button;
    private float gazeTimer;
    private bool isGazedAt;
    private bool hasClicked;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void OnCardboardGazeEnter()
    {
        gazeTimer = 0f;
        hasClicked = false;

        isGazedAt = button != null && button.interactable;

        if (isGazedAt && GazeReticleUI.Instance != null)
        {
            GazeReticleUI.Instance.Show();
        }
    }

    public void OnCardboardGazeExit()
    {
        gazeTimer = 0f;
        isGazedAt = false;
        hasClicked = false;

        if (GazeReticleUI.Instance != null)
        {
            GazeReticleUI.Instance.Hide();
        }
    }

    public void OnCardboardGazeClick()
    {
        if (button == null || !button.interactable || hasClicked)
            return;

        hasClicked = true;
        button.onClick.Invoke();
    }

    private void Update()
    {
        if (!isGazedAt || hasClicked || button == null)
            return;

        if (!button.interactable)
            return;

        float duration = Mathf.Max(0.01f, dwellTime);

        gazeTimer += Time.unscaledDeltaTime;

        if (GazeReticleUI.Instance != null)
        {
            GazeReticleUI.Instance.SetProgress(
                gazeTimer / duration);
        }

        if (gazeTimer >= duration)
        {
            hasClicked = true;

            if (GazeReticleUI.Instance != null)
            {
                GazeReticleUI.Instance.SetProgress(1f);
            }

            button.onClick.Invoke();
        }
    }

    private void OnDisable()
    {
        gazeTimer = 0f;
        isGazedAt = false;
        hasClicked = false;

        if (GazeReticleUI.Instance != null)
        {
            GazeReticleUI.Instance.Hide();
        }
    }
}
