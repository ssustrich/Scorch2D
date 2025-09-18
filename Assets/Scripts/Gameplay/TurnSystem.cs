using System.Collections;
using UnityEngine;


public class TurnSystem : MonoBehaviour
{
    public GameObject bulletPrefab; // assign in Inspector
    public float bulletSpeedScale = 1f; // tweak from Inspector if you like

    TankState CurrentState => currentTank ? currentTank.GetComponent<TankState>() : null;

    TankState OtherState => otherTank ? otherTank.GetComponent<TankState>() : null;

    // Call this whenever a turn begins for a tank:
    [Header("Hold-to-adjust")]
    public float angleSpeedDegPerSec = 120f;
    public float powerUnitsPerSec = 120f;
    float _angleF;
    float _powerF;

    [Header("Refs")]
    public TerrainMask terrain;
    public Transform currentTank;
    public Transform otherTank;

    [Header("Shot")]
    [Range(0, 180)] public int angleDeg = 45;
    [Range(10, 200)] public int power = 100;
    public float gravity = 9.81f;
    public float windAccelX = 0f;      // m/s^2
    public float simTick = 1f / 120f;  // seconds per tick
    public int maxTicks = 2000;
    public int explosionRadius = 16;

    bool _isFiring;


    void LoadAimFromCurrentTank()
    {
        var s = CurrentState;
        if (s != null)
        {
            // Load from this tank's saved state
            angleDeg = s.angleDeg;
            power = s.power;

            // CRUCIAL: keep the float working copies in sync,
            // otherwise Update() will stomp the ints next frame.
            _angleF = angleDeg;
            _powerF = power;

            // (Optional) draw last trajectory ghost here
            DrawGhostPath(s);
        }
    }

    // Optional: quick ‘ghost’ using Debug lines in Scene/Game view
    void DrawGhostPath(TankState s)
    {
        if (s == null || !s.hasLastShot) return;
        var path = s.GetLastPath();
        for (int i = 1; i < path.Count; i++)
            Debug.DrawLine(path[i - 1], path[i], new Color(1f, 0.8f, 0f, 0.5f), 2f);
    }

    void SaveAimToCurrentTank()
    {
        CurrentState?.SaveAim(angleDeg, power);
    }


    void Start()
    {
        Debug.Log("Turn System Started");

        _angleF = angleDeg;
        _powerF = power;

        LoadAimFromCurrentTank();

    }



    void Update()
    {
        if (_isFiring || currentTank == null || terrain == null) return;

        float dt = Time.unscaledDeltaTime; // don’t depend on timescale

        // HOLD LEFT/RIGHT to change angle continuously
        if (Input.GetKey(KeyCode.LeftArrow)) _angleF -= angleSpeedDegPerSec * dt;
        if (Input.GetKey(KeyCode.RightArrow)) _angleF += angleSpeedDegPerSec * dt;

        // HOLD UP/DOWN to change power continuously
        if (Input.GetKey(KeyCode.UpArrow)) _powerF += powerUnitsPerSec * dt;
        if (Input.GetKey(KeyCode.DownArrow)) _powerF -= powerUnitsPerSec * dt;

        // Clamp and round into your int fields (used by sim)
        _angleF = Mathf.Clamp(_angleF, 0f, 180f);
        _powerF = Mathf.Clamp(_powerF, 10f, 200f);
        angleDeg = Mathf.RoundToInt(_angleF);
        power = Mathf.RoundToInt(_powerF);

        // One-shot actions
        if (Input.GetKeyDown(KeyCode.Space)) Fire();
        if (Input.GetKeyDown(KeyCode.Tab)) EndTurn();
    }

    public void Fire()
    {
        if (_isFiring) return;
        _isFiring = true;

        // Save what they fired with (so even if they change mid-flight, we keep this)
        SaveAimToCurrentTank();

        Vector2 start = currentTank.position + new Vector3(0, 8, 0);
        float v0 = power * 0.75f;
        float rad = angleDeg * Mathf.Deg2Rad;
        Vector2 vel = new Vector2(Mathf.Cos(rad) * v0, Mathf.Sin(rad) * v0);

        var go = Instantiate(bulletPrefab, start, Quaternion.identity);
        var b = go.GetComponent<Bullet>() ?? go.AddComponent<Bullet>();
        b.velocity = vel;
        b.gravity = gravity;
        b.windAccelX = windAccelX;
        b.speedScale = bulletSpeedScale;
        b.terrain = terrain;
        b.explosionRadius = explosionRadius;

        // NEW: remember last shot on this tank
        var who = CurrentState; // capture current tank's state now
        b.OnExplodedOrLost = (impact, path) =>
        {
            who?.SaveLastShot(impact, windAccelX, path);
        };

        StartCoroutine(WaitForBullet(go));
    }

    System.Collections.IEnumerator WaitForBullet(GameObject go)
    {
        while (go != null) yield return null;
        _isFiring = false;
        EndTurn();
    }

    IEnumerator FireRoutine()
    {
        _isFiring = true;

        // Start point slightly above tank
        Vector2 p = currentTank.position + new Vector3(0, 8, 0);

        // Power -> initial speed (tweak scale as you like)
        float v0 = power * 0.75f;
        float rad = angleDeg * Mathf.Deg2Rad;
        Vector2 v = new Vector2(Mathf.Cos(rad) * v0, Mathf.Sin(rad) * v0);

        float dt = simTick;
        int ticks = 0;

        while (ticks++ < maxTicks)
        {
            // integrate acceleration
            v.x += windAccelX * dt;
            v.y += -gravity * dt;

            // integrate velocity
            p += v * dt;

            int xi = Mathf.RoundToInt(p.x);
            int yi = Mathf.RoundToInt(p.y);

            // out of terrain bounds → stop
            if (!terrain.InBounds(xi, yi)) break;

            // hit ground?
            if (terrain.IsSolid(xi, yi))
            {
                terrain.CarveCircle(xi, yi, explosionRadius);
                break;
            }

            yield return null; // 1 sim step per frame (fine for now)
        }

        _isFiring = false;
        EndTurn();
    }

    void EndTurn()
    {
        // Save current tank's aim
        SaveAimToCurrentTank();

        // swap tanks
        var t = currentTank; currentTank = otherTank; otherTank = t;

        // wind variety
        windAccelX = Random.Range(-1, 2) * 0.5f;

        // Load the new current tank's aim
        LoadAimFromCurrentTank();

        Debug.Log($"[TurnSystem] EndTurn → wind {windAccelX}, angle {angleDeg}, power {power}");
    }
}