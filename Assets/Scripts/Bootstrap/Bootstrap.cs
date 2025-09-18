using UnityEngine;
using System.Collections.Generic;

public class Bootstrap : MonoBehaviour
{
    public TerrainMask terrain;
    public TurnSystem turnSystem;

    readonly List<Transform> tanks = new List<Transform>();

    void Start()
    {
        Application.targetFrameRate = 60;
        if (!terrain) terrain = FindObjectOfType<TerrainMask>();
        if (!turnSystem) turnSystem = FindObjectOfType<TurnSystem>();

        int n = GameConfig.I ? Mathf.Clamp(GameConfig.I.numTanks, 2, 8) : 2;

        // Simple spread along ground
        float w = terrain ? terrain.width : 512f;
        for (int i = 0; i < n; i++)
        {
            float x = Mathf.Lerp(60f, w - 60f, i / Mathf.Max(1f, (n - 1f)));
            float y = 140f + (i % 2 == 0 ? 0f : 20f);
            var color = Color.HSVToRGB(i / Mathf.Max(1f, n - 0.999f), 0.7f, 0.95f);
            var t = SpawnTank(new Vector2(x, y), color);
            tanks.Add(t);
        }

        // Give list to TurnSystem
        if (turnSystem)
        {
            turnSystem.terrain = terrain;
            turnSystem.SetTanks(tanks);
            // Apply gravity from config
            if (GameConfig.I) turnSystem.gravity = GameConfig.I.gravity;
        }

        // Camera
        var cam = Camera.main;
        if (cam)
        {
            cam.orthographic = true;
            cam.orthographicSize = terrain ? terrain.height * 0.6f : 200f;
            cam.transform.position = new Vector3(terrain ? terrain.width * 0.5f : 256f,
                                                 terrain ? terrain.height * 0.5f : 128f, -10f);
        }
    }

    Transform SpawnTank(Vector2 pos, Color c)
    {
        var go = new GameObject("Tank");
        go.transform.position = new Vector3(pos.x, pos.y, 0);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = MakeRectSprite(10, 6, c);
        go.AddComponent<TankState>(); // per-tank aim state
        return go.transform;
    }

    Sprite MakeRectSprite(int w, int h, Color c)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false, false);
        var px = new Color32[w * h];
        for (int i = 0; i < px.Length; i++) px[i] = c;
        tex.SetPixels32(px);
        tex.filterMode = FilterMode.Point;
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.2f), 1f);
    }
}