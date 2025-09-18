using UnityEngine;
using System;
using System.Collections.Generic;

public class Bullet : MonoBehaviour
{
    public Vector2 velocity;
    public float gravity = 9.81f;
    public float windAccelX = 0f;
    public float speedScale = 1f;
    public TerrainMask terrain;
    public int explosionRadius = 16;

    // NEW: reporting back
    public Action<Vector2, List<Vector2>> OnExplodedOrLost;

    // collect a light path (every frame)
    readonly List<Vector2> _path = new List<Vector2>(256);

    void Awake()
    {
        _path.Clear();
        _path.Add(transform.position);
    }

    void Update()
    {
        float dt = Time.deltaTime * speedScale;

        velocity.x += windAccelX * dt;
        velocity.y += -gravity * dt;

        transform.position += (Vector3)(velocity * dt);
        _path.Add(transform.position);

        int xi = Mathf.RoundToInt(transform.position.x);
        int yi = Mathf.RoundToInt(transform.position.y);

        if (!terrain.InBounds(xi, yi))
        {
            OnExplodedOrLost?.Invoke(transform.position, _path);
            Destroy(gameObject);
            return;
        }

        if (terrain.IsSolid(xi, yi))
        {
            terrain.CarveCircle(xi, yi, explosionRadius);
            OnExplodedOrLost?.Invoke(transform.position, _path);
            Destroy(gameObject);
        }
    }
}
