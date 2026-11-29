
using UnityEngine;

public class GazePlusMinusButton : MonoBehaviour
{
    [Header("Controlador da equação")]
    [SerializeField]
    private EquationNumberController numberController;

    [Header("Configuração do coeficiente")]
    [SerializeField, Range(0, 2)]
    private int coefficientIndex = 0;

    [SerializeField]
    private int changeAmount = 1;

    [Header("Interação por olhar")]
    [SerializeField]
    private float dwellTime = 1f;

    [SerializeField, Min(0.05f)]
    private float repeatInterval = 1f;

    private float gazeTimer;
    private float repeatTimer;

    private bool isGazedAt;
    private bool hasActivated;

    private int interactiveLayer;
    private int defaultLayer;

    private void Awake()
    {
        interactiveLayer = LayerMask.NameToLayer("Interactive");
        defaultLayer = LayerMask.NameToLayer("Default");
    }

    private void Start()
    {
        if (numberController == null)
        {
            Debug.LogError(
                "EquationNumberController não atribuído!",
                gameObject);
        }

        if (interactiveLayer < 0 || defaultLayer < 0)
        {
            Debug.LogError(
                "Confira se as Layers Interactive e Default existem.",
                gameObject);
            return;
        }

        RefreshInteractionLayer();
    }

    public void OnCardboardGazeEnter()
    {
        if (!CanChange())
        {
            RefreshInteractionLayer();
            return;
        }

        gazeTimer = 0f;
        repeatTimer = 0f;
        hasActivated = false;
        isGazedAt = true;

        if (GazeReticleUI.Instance != null)
        {
            GazeReticleUI.Instance.Show();
        }
    }

    public void OnCardboardGazeExit()
    {
        StopGaze();
    }

    private void Update()
    {
        RefreshInteractionLayer();

        if (!isGazedAt)
            return;

        float deltaTime = Time.unscaledDeltaTime;

        if (!hasActivated)
        {
            float duration = Mathf.Max(0.01f, dwellTime);

            gazeTimer += deltaTime;

            if (GazeReticleUI.Instance != null)
            {
                GazeReticleUI.Instance.SetProgress(
                    gazeTimer / duration);
            }

            if (gazeTimer >= duration)
            {
                if (ActivateCoefficient())
                {
                    hasActivated = true;
                    repeatTimer = 0f;

                    if (GazeReticleUI.Instance != null)
                    {
                        GazeReticleUI.Instance.SetProgress(0f);
                    }

                    RefreshInteractionLayer();
                }
                else
                {
                    RefreshInteractionLayer();
                }
            }
        }
        else
        {
            float interval = Mathf.Max(0.05f, repeatInterval);

            repeatTimer += deltaTime;

            if (GazeReticleUI.Instance != null)
            {
                GazeReticleUI.Instance.SetProgress(
                    repeatTimer / interval);
            }

            if (repeatTimer >= interval)
            {
                if (ActivateCoefficient())
                {
                    repeatTimer = 0f;

                    if (GazeReticleUI.Instance != null)
                    {
                        GazeReticleUI.Instance.SetProgress(0f);
                    }

                    RefreshInteractionLayer();
                }
                else
                {
                    RefreshInteractionLayer();
                }
            }
        }
    }

    private bool CanChange()
    {
        return numberController != null &&
               numberController.CanChangeCoefficient(
                   coefficientIndex,
                   changeAmount);
    }

    private bool ActivateCoefficient()
    {
        if (!CanChange())
            return false;

        numberController.ChangeCoefficient(
            coefficientIndex,
            changeAmount);

        return true;
    }

    private void RefreshInteractionLayer()
    {
        if (interactiveLayer < 0 || defaultLayer < 0)
            return;

        bool canChange = CanChange();

        int desiredLayer = canChange
            ? interactiveLayer
            : defaultLayer;

        if (gameObject.layer != desiredLayer)
        {
            gameObject.layer = desiredLayer;
        }

        if (!canChange && isGazedAt)
        {
            StopGaze();
        }
    }

    private void StopGaze()
    {
        gazeTimer = 0f;
        repeatTimer = 0f;
        isGazedAt = false;
        hasActivated = false;

        if (GazeReticleUI.Instance != null)
        {
            GazeReticleUI.Instance.Hide();
        }
    }

    private void OnDisable()
    {
        StopGaze();
    }
}
