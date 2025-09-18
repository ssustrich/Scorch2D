using UnityEngine;
using System.Collections.Generic;

public class TankState : MonoBehaviour
{
    [Header("Saved aim per tank")]
    [Range(0, 180)] public int angleDeg = 45;
    [Range(10, 200)] public int power = 100;

    [Header("Last shot (for ghost)")]
    public bool hasLastShot;
    public Vector2 lastImpact;
    public float lastWind;
    [SerializeField] List<Vector2> lastPath = new List<Vector2>(256);

    public IReadOnlyList<Vector2> GetLastPath() => lastPath;

    public void SaveAim(int angle, int pwr)
    {
        angleDeg = Mathf.Clamp(angle, 0, 180);
        power = Mathf.Clamp(pwr, 10, 200);
    }

    public void SaveLastShot(Vector2 impact, float wind, List<Vector2> path)
    {
        hasLastShot = true;
        lastImpact = impact;
        lastWind = wind;
        lastPath.Clear();
        if (path != null) lastPath.AddRange(path);
    }

    public void ClearLastShot() { hasLastShot = false; lastPath.Clear(); }
}
