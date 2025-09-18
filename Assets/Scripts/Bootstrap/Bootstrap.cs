using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    public TerrainMask terrain;
    public TurnSystem turnSystem;

    Transform _tankA, _tankB;

    void Start()
    {
        Debug.Log("Bootstrap Start spawning tanks");
        Application.targetFrameRate = 60;

        if (!terrain) terrain = FindObjectOfType<TerrainMask>();
        if (!turnSystem) turnSystem = FindObjectOfType<TurnSystem>();

        // Spawn two simple colored rectangles
        _tankA = SpawnTank(new Vector2(100, 110), new Color(0.85f, 0.2f, 0.2f));
        _tankB = SpawnTank(new Vector2(420, 130), new Color(0.2f, 0.6f, 0.95f));

        // Wire TurnSystem
        if (turnSystem)
        {
            turnSystem.terrain = terrain;
            turnSystem.currentTank = _tankA;
            turnSystem.otherTank = _tankB;
        }

        // Camera framing (orthographic 2D)
        var cam = Camera.main;
        if (cam)
        {
            cam.orthographic = true;
            // Fit most of the terrain; size is vertical half-size in world units
            cam.orthographicSize = terrain ? terrain.height * 0.6f : 160f;
            cam.transform.position = new Vector3(
                terrain ? terrain.width * 0.5f : 256f,
                terrain ? terrain.height * 0.5f : 128f,
                -10f
            );
        }
    }

    Transform SpawnTank(Vector2 pos, Color c)
    {
        var go = new GameObject("Tank");
        go.transform.position = new Vector3(pos.x, pos.y, 0);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = MakeRectSprite(10, 6, c);
        // NEW: add per-tank state
        var state = go.AddComponent<TankState>();
        state.angleDeg = 45;
        state.power = 100;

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
        // pivot near bottom so it hugs ground
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.2f), 1f);
    }
}
