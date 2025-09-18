using UnityEngine;
using System.Collections.Generic;

public class TurnSystem : MonoBehaviour
{
    public TerrainMask terrain;
    public GameObject bulletPrefab;
    public float bulletSpeedScale = 1f;

    [Header("Shot")]
    [Range(0, 180)] public int angleDeg = 45;
    [Range(10, 200)] public int power = 100;
    public float gravity = 9.81f;
    public float windAccelX = 0f;
    public int explosionRadius = 16;

    [Header("Hold-to-adjust")]
    public float angleSpeedDegPerSec = 120f;
    public float powerUnitsPerSec = 120f;

    float _angleF, _powerF;
    bool _isFiring;

    readonly List<Transform> _tanks = new List<Transform>();
    int _turnIndex = 0;

    public void SetTanks(List<Transform> t)
    {
        _tanks.Clear();
        _tanks.AddRange(t);
        _turnIndex = 0;
        LoadAimFromCurrentTank();
        ApplyWindForNewTurn(initial: true);
    }

    Transform CurrentTank => (_tanks.Count > 0) ? _tanks[_turnIndex] : null;
    TankState CurrentState => CurrentTank ? CurrentTank.GetComponent<TankState>() : null;

    void Start()
    {
        _angleF = angleDeg;
        _powerF = power;
    }

    void Update()
    {
        if (_isFiring || terrain == null || CurrentTank == null) return;
        float dt = Time.unscaledDeltaTime;

        if (Input.GetKey(KeyCode.LeftArrow)) _angleF -= angleSpeedDegPerSec * dt;
        if (Input.GetKey(KeyCode.RightArrow)) _angleF += angleSpeedDegPerSec * dt;
        if (Input.GetKey(KeyCode.UpArrow)) _powerF += powerUnitsPerSec * dt;
        if (Input.GetKey(KeyCode.DownArrow)) _powerF -= powerUnitsPerSec * dt;

        _angleF = Mathf.Clamp(_angleF, 0f, 180f);
        _powerF = Mathf.Clamp(_powerF, 10f, 200f);
        angleDeg = Mathf.RoundToInt(_angleF);
        power = Mathf.RoundToInt(_powerF);

        if (Input.GetKeyDown(KeyCode.Space)) Fire();
        if (Input.GetKeyDown(KeyCode.Tab)) EndTurn();
    }

    void LoadAimFromCurrentTank()
    {
        var s = CurrentState;
        if (s != null)
        {
            angleDeg = s.angleDeg;
            power = s.power;
        }
        _angleF = angleDeg;
        _powerF = power;
    }

    void SaveAimToCurrentTank()
    {
        CurrentState?.SaveAim(angleDeg, power);
    }

    void ApplyWindForNewTurn(bool initial = false)
    {
        if (!GameConfig.I) { if (!initial) Debug.Log("No GameConfig; using existing wind."); return; }

        switch (GameConfig.I.windMode)
        {
            case WindMode.None:
                windAccelX = 0f;
                break;
            case WindMode.Constant:
                windAccelX = GameConfig.I.windConstant;
                break;
            case WindMode.RandomEachTurn:
                var lo = Mathf.Min(GameConfig.I.windMin, GameConfig.I.windMax);
                var hi = Mathf.Max(GameConfig.I.windMin, GameConfig.I.windMax);
                windAccelX = Random.Range(lo, hi);
                break;
        }
        gravity = GameConfig.I.gravity;
        // Optional: Debug.Log($"Wind set to {windAccelX:F2}, gravity {gravity:F2}");
    }

    public void Fire()
    {
        if (_isFiring || bulletPrefab == null) return;
        _isFiring = true;

        SaveAimToCurrentTank();

        Vector2 start = CurrentTank.position + new Vector3(0, 8, 0);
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

        var who = CurrentState;
        b.OnExplodedOrLost = (impact, path) => { who?.SaveLastShot(impact, windAccelX, path); };

        StartCoroutine(WaitForBullet(go));
    }

    System.Collections.IEnumerator WaitForBullet(GameObject go)
    {
        while (go != null) yield return null;
        _isFiring = false;
        EndTurn();
    }

    void EndTurn()
    {
        SaveAimToCurrentTank();
        if (_tanks.Count == 0) return;
        _turnIndex = (_turnIndex + 1) % _tanks.Count;
        ApplyWindForNewTurn();
        LoadAimFromCurrentTank();
    }
}
