using UnityEngine;
using System;

public class TerrainMask : MonoBehaviour
{
    [Header("Texture size (world units = pixels)")]
    public int width = 512;
    public int height = 256;
    public bool fillSolid = true;

    Texture2D _tex;
    Color32[] _pixels;
    SpriteRenderer _sr;

    void Awake()
    {
        Debug.Log("TerrainMask Awake running");

        _sr = GetComponent<SpriteRenderer>();
        if (_sr == null) _sr = gameObject.AddComponent<SpriteRenderer>();

        _tex = new Texture2D(width, height, TextureFormat.RGBA32, false, false);
        _pixels = new Color32[width * height];

        // Simple sloped ground: everything below a line is solid
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int groundY = height / 3 + (x - width / 2) / 8; // tweak slope here
                bool solid = fillSolid && y <= groundY;
                _pixels[y * width + x] = new Color32(34, 160, 34, (byte)(solid ? 255 : 0));
            }
        }

        _tex.SetPixels32(_pixels);
        _tex.filterMode = FilterMode.Point;
        _tex.wrapMode = TextureWrapMode.Clamp;
        _tex.Apply();

        // Pivot at bottom-left so (world x,y) map 1:1 to pixels
        var sprite = Sprite.Create(_tex, new Rect(0, 0, width, height), new Vector2(0, 0), 1f);
        _sr.sprite = sprite;

        transform.position = Vector3.zero;   // keep at (0,0)
        transform.localScale = Vector3.one;  // 1 unit = 1 pixel
    }

    public bool InBounds(int x, int y) => (uint)x < (uint)width && (uint)y < (uint)height;
    public bool IsSolid(int x, int y) => InBounds(x, y) && _pixels[y * width + x].a > 0;

    public void CarveCircle(int cx, int cy, int radius)
    {
        int r2 = radius * radius;
        int xMin = Math.Max(cx - radius, 0);
        int xMax = Math.Min(cx + radius, width - 1);
        int yMin = Math.Max(cy - radius, 0);
        int yMax = Math.Min(cy + radius, height - 1);

        for (int y = yMin; y <= yMax; y++)
        {
            int dy = y - cy; int dy2 = dy * dy; int row = y * width;
            for (int x = xMin; x <= xMax; x++)
            {
                int dx = x - cx;
                if (dx * dx + dy2 <= r2)
                {
                    var c = _pixels[row + x];
                    c.a = 0;                 // carve a hole
                    _pixels[row + x] = c;
                }
            }
        }
        _tex.SetPixels32(_pixels);
        _tex.Apply(false, false);
    }
}
