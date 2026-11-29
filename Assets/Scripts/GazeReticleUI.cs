
using UnityEngine;
using UnityEngine.UI;

public class GazeReticleUI : MonoBehaviour
{
    public static GazeReticleUI Instance { get; private set; }

    [Header("Imagens")]
    [SerializeField] private Image outlineImage;
    [SerializeField] private Image progressImage;

    [Header("Cores")]
    [SerializeField] private Color outlineColor =
        new Color(0.8f, 1f, 1f, 0.75f);

    [SerializeField] private Color progressColor =
        new Color(0.1f, 0.95f, 0.85f, 1f);

    [Header("Aparência")]
    [SerializeField, Range(0.03f, 0.40f)]
    private float ringThickness = 0.10f;

    [SerializeField, Range(64, 512)]
    private int textureResolution = 128;

    private Sprite ringSprite;
    private Texture2D ringTexture;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("Já existe outro GazeReticleUI ativo.");
            enabled = false;
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (outlineImage == null || progressImage == null)
        {
            Debug.LogError("Configure as duas imagens do GazeReticleUI.");
            enabled = false;
            return;
        }

        ringSprite = CreateRingSprite();

        outlineImage.sprite = ringSprite;
        progressImage.sprite = ringSprite;

        outlineImage.type = Image.Type.Simple;

        progressImage.type = Image.Type.Filled;
        progressImage.fillMethod = Image.FillMethod.Radial360;
        progressImage.fillOrigin = (int)Image.Origin360.Top;
        progressImage.fillClockwise = true;

        outlineImage.color = outlineColor;
        progressImage.color = progressColor;

        outlineImage.raycastTarget = false;
        progressImage.raycastTarget = false;

        Hide();
    }

    private Sprite CreateRingSprite()
    {
        int size = Mathf.Clamp(textureResolution, 64, 512);

        ringTexture = new Texture2D(
            size, size, TextureFormat.RGBA32, false);

        ringTexture.filterMode = FilterMode.Bilinear;
        ringTexture.wrapMode = TextureWrapMode.Clamp;

        Color32[] pixels = new Color32[size * size];

        float outerRadius = 0.48f;
        float innerRadius = outerRadius - ringThickness;
        float antialias = 1.5f / size;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = ((x + 0.5f) / size - 0.5f) * 2f;
                float dy = ((y + 0.5f) / size - 0.5f) * 2f;

                float radius = Mathf.Sqrt(dx * dx + dy * dy);

                float outerAlpha = Mathf.Clamp01(
                    (outerRadius - radius) / antialias + 0.5f);

                float innerAlpha = Mathf.Clamp01(
                    (radius - innerRadius) / antialias + 0.5f);

                float alpha = Mathf.Min(outerAlpha, innerAlpha);

                pixels[y * size + x] = new Color32(
                    255, 255, 255,
                    (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        ringTexture.SetPixels32(pixels);
        ringTexture.Apply();

        return Sprite.Create(
            ringTexture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect);
    }

    public void Show()
    {
        if (outlineImage == null || progressImage == null)
            return;

        outlineImage.enabled = true;
        progressImage.enabled = true;

        progressImage.fillAmount = 0f;
    }

    public void Hide()
    {
        if (outlineImage == null || progressImage == null)
            return;

        outlineImage.enabled = false;
        progressImage.enabled = false;

        progressImage.fillAmount = 0f;
    }

    public void SetProgress(float value)
    {
        if (progressImage == null)
            return;

        progressImage.fillAmount = Mathf.Clamp01(value);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;

        if (ringSprite != null)
            Destroy(ringSprite);

        if (ringTexture != null)
            Destroy(ringTexture);
    }
}
