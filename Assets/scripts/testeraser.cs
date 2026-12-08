
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public class SpriteEraser : MonoBehaviour
{
    [Header("Brush Settings")]
    [SerializeField] private int brushRadius = 25;

    [Header("Particles")]
    [SerializeField] private ParticleSystem eraseParticles;

    private SpriteRenderer spriteRenderer;
    private Texture2D editableTexture;
    private Collider2D spriteCollider;
    private Vector2Int? lastPixelPos;
    private bool erasedPixel;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteCollider = GetComponent<Collider2D>();

        Sprite origSprite = spriteRenderer.sprite;
        Texture2D origTex = origSprite.texture;
        Rect texRect = origSprite.textureRect;

        int width = Mathf.RoundToInt(texRect.width);
        int height = Mathf.RoundToInt(texRect.height);

        // pixely jen tohohle spritu
        editableTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        Color[] pixels = origTex.GetPixels(
            Mathf.RoundToInt(texRect.x),
            Mathf.RoundToInt(texRect.y),
            width,
            height
        );
        editableTexture.SetPixels(pixels);
        editableTexture.Apply();

        Vector2 normalizedPivot = new Vector2(
            origSprite.pivot.x / origSprite.rect.width,
            origSprite.pivot.y / origSprite.rect.height
        );

        spriteRenderer.sprite = Sprite.Create(
            editableTexture,
            new Rect(0, 0, width, height),
            normalizedPivot,
            origSprite.pixelsPerUnit
        );
        SetParticlesActive(false);
    }

    private void Update()
    {      erasedPixel = false;

        if (Input.GetMouseButton(0))
        {
            Vector3 mouseScreen = Input.mousePosition;
            mouseScreen.z = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);
            Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreen);

            if (spriteCollider.OverlapPoint(mouseWorldPos))
            {
                Vector2Int currentPixel = WorldToPixel(mouseWorldPos);

                if (lastPixelPos.HasValue)
                    EraseLine(lastPixelPos.Value, currentPixel);
                else
                    EraseCircle(currentPixel.x, currentPixel.y);

            if (erasedPixel)
            {
                editableTexture.Apply();
                UpdateParticlePostition(mouseWorldPos);
            }

                lastPixelPos = currentPixel;
            }
            else
            {
                lastPixelPos = null;
            }
        }
        else if (Input.GetMouseButtonUp(0))
        {
            lastPixelPos = null;
        }
        SetParticlesActive(erasedPixel);
    }

    private void UpdateParticlePostition(Vector2 worldPos)
    {
        if (eraseParticles == null) return;
        eraseParticles.transform.position = new Vector3(worldPos.x, worldPos.y, eraseParticles.transform.position.z);
    }

    private void SetParticlesActive(bool isActive)
    {
        if (eraseParticles == null) return;

        var emission = eraseParticles.emission;
        emission.enabled = isActive;

        if (isActive && !eraseParticles.isPlaying)
            eraseParticles.Play();
        

    }

    private Vector2Int WorldToPixel(Vector2 worldPos)
    {
        Vector2 localPos = transform.InverseTransformPoint(worldPos);
        Bounds localBounds = spriteRenderer.sprite.bounds;

        float normX = (localPos.x - localBounds.min.x) / localBounds.size.x;
        float normY = (localPos.y - localBounds.min.y) / localBounds.size.y;

        int px = Mathf.Clamp(Mathf.RoundToInt(normX * editableTexture.width), 0, editableTexture.width - 1);
        int py = Mathf.Clamp(Mathf.RoundToInt(normY * editableTexture.height), 0, editableTexture.height - 1);

        return new Vector2Int(px, py);
    }

    private void EraseLine(Vector2Int start, Vector2Int end)
    {
        float distance = Vector2Int.Distance(start, end);
        int steps = Mathf.Max(1, Mathf.CeilToInt(distance));

        for (int i = 0; i <= steps; i++)
        {
            float t = i / (float)steps;
            int x = Mathf.RoundToInt(Mathf.Lerp(start.x, end.x, t));
            int y = Mathf.RoundToInt(Mathf.Lerp(start.y, end.y, t));
            EraseCircle(x, y);
        }
    }

    private void EraseCircle(int centerX, int centerY)
    {
        int rSquared = brushRadius * brushRadius;

        for (int x = centerX - brushRadius; x <= centerX + brushRadius; x++)
        {
            for (int y = centerY - brushRadius; y <= centerY + brushRadius; y++)
            {
                if (x < 0 || x >= editableTexture.width || y < 0 || y >= editableTexture.height)
                    continue;

                int dx = x - centerX;
                int dy = y - centerY;

                if (dx * dx + dy * dy <= rSquared)
                {   if (editableTexture.GetPixel(x, y).a > 0.01f)
                    {
                        editableTexture.SetPixel(x, y, Color.clear);
                        erasedPixel = true;
                    }
                    editableTexture.SetPixel(x, y, Color.clear);
                }
            }
        }
    }
}
