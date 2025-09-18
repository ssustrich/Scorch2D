using UnityEngine;

public enum WindMode { None, Constant, RandomEachTurn }

public class GameConfig : MonoBehaviour
{
    public static GameConfig I { get; private set; }

    [Header("Match Settings")]
    [Range(2, 8)] public int numTanks = 2;
    public int mapSeed = 12345;

    [Header("Gravity")]
    [Range(1f, 30f)] public float gravity = 9.81f;

    [Header("Wind/Weather")]
    public WindMode windMode = WindMode.RandomEachTurn;
    public float windConstant = 0f;          // used if Constant
    public float windMin = -1.0f;            // used if Random
    public float windMax = 1.0f;            // used if Random

    void Awake()
    {
        if (I && I != this) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
    }
}
