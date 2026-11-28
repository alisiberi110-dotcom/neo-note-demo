
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(LineRenderer))]
public class LineWidthGradient : MonoBehaviour
{
    [SerializeField]
    private Gradient gradient = new Gradient();

    private const int TextureWidth = 256;

    private static readonly int GradientTexID =
        Shader.PropertyToID("_GradientTex");

    private LineRenderer line;
    private Texture2D gradientTexture;
    private MaterialPropertyBlock properties;

    private void OnEnable()
    {
        Initialize();
    }

    private void OnValidate()
    {
        if (isActiveAndEnabled)
            Initialize();
    }

    private void Initialize()
    {
        if (line == null)
            line = GetComponent<LineRenderer>();

        if (properties == null)
            properties = new MaterialPropertyBlock();

        CreateGradientTexture();
        ApplyTexture();
    }

    private void CreateGradientTexture()
    {
        if (gradient == null)
            gradient = new Gradient();

        if (gradientTexture == null)
        {
            gradientTexture = new Texture2D(
                TextureWidth,
                1,
                TextureFormat.RGBA32,
                false
            );

            gradientTexture.name = "Line Gradient Texture";
            gradientTexture.wrapMode = TextureWrapMode.Clamp;
            gradientTexture.filterMode = FilterMode.Bilinear;
            gradientTexture.hideFlags = HideFlags.HideAndDontSave;
        }

        Color32[] pixels = new Color32[TextureWidth];

        for (int i = 0; i < TextureWidth; i++)
        {
            float t = i / (float)(TextureWidth - 1);

            pixels[i] = gradient.Evaluate(t);
        }

        gradientTexture.SetPixels32(pixels);
        gradientTexture.Apply(false, false);
    }

    private void ApplyTexture()
    {
        if (line == null || gradientTexture == null)
            return;

        line.GetPropertyBlock(properties);

        properties.SetTexture(
            GradientTexID,
            gradientTexture
        );

        line.SetPropertyBlock(properties);
    }

    public void RefreshGradient()
    {
        CreateGradientTexture();
        ApplyTexture();
    }

    private void OnDisable()
    {
        if (gradientTexture != null)
        {
            if (Application.isPlaying)
                Destroy(gradientTexture);
            else
                DestroyImmediate(gradientTexture);

            gradientTexture = null;
        }
    }
}
