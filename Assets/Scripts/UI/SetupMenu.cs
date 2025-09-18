using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine;


public class SetupMenu : MonoBehaviour
{
    [Header("# Tanks (2–8)")]
    [SerializeField] TMP_Dropdown dropdownTanks;


    [Header("Wind/Weather")]
    [SerializeField] TMP_Dropdown dropdownWindMode;

    [SerializeField] Slider sliderWindMin;
    [SerializeField] Slider sliderWindMax;

    [Header("Gravity")]
    [SerializeField] Slider sliderGravity;

    [Header("Map Seed")]

    [SerializeField] TMP_InputField inputSeed;

    [Header("Start")]
    [SerializeField] Button buttonStart;

    void Start()
    {
        // Populate tanks dropdown 2..8

        dropdownTanks.ClearOptions();
        var opts = new System.Collections.Generic.List<TMP_Dropdown.OptionData>();
        for (int n = 2; n <= 8; n++) opts.Add(new TMP_Dropdown.OptionData(n.ToString()));
        dropdownTanks.AddOptions(opts);
        dropdownTanks.value = GameConfig.I ? (GameConfig.I.numTanks - 2) : 0;

        // Wind mode dropdown

        dropdownWindMode.ClearOptions();
        dropdownWindMode.AddOptions(new System.Collections.Generic.List<TMP_Dropdown.OptionData>{
            new TMP_Dropdown.OptionData("None"),
            new TMP_Dropdown.OptionData("Constant"),
            new TMP_Dropdown.OptionData("Random Each Turn")
        });
        dropdownWindMode.value = (int)(GameConfig.I ? GameConfig.I.windMode : WindMode.RandomEachTurn);


        // Sliders & seed
        if (GameConfig.I)
        {
            sliderWindMin.value = GameConfig.I.windMin;
            sliderWindMax.value = GameConfig.I.windMax;
            sliderGravity.value = GameConfig.I.gravity;

            inputSeed.text = GameConfig.I.mapSeed.ToString();

        }

        dropdownWindMode.onValueChanged.AddListener(_ => RefreshWindUI());
        RefreshWindUI();

        buttonStart.onClick.AddListener(OnStart);
    }

    void RefreshWindUI()
    {
        var mode = (WindMode)dropdownWindMode.value;
        bool isRandom   = mode == WindMode.RandomEachTurn;
        bool isConstant = mode == WindMode.Constant;

        sliderWindMin.interactable = isRandom;
        sliderWindMax.interactable = isRandom;

        // If Constant, reuse sliderWindMin as "Constant value" if you want,
        // but we'll just ignore and use GameConfig.windConstant (set from WindMin).
        if (isConstant) {
            // Optional UX: label WindMin as "Constant Wind" in the UI
        }
    }

    void OnStart()
    {
        Debug.Log("Start button clicked");

        if (!GameConfig.I) return;

        GameConfig.I.numTanks = dropdownTanks.value + 2;
        GameConfig.I.windMode = (WindMode)dropdownWindMode.value;
        GameConfig.I.windMin  = sliderWindMin.value;
        GameConfig.I.windMax  = sliderWindMax.value;
        // For simplicity, use windMin slider as constant value when Constant mode
        GameConfig.I.windConstant = sliderWindMin.value;
        GameConfig.I.gravity = sliderGravity.value;

        int seedParsed = GameConfig.I.mapSeed;

        int.TryParse(inputSeed.text, out seedParsed);

        GameConfig.I.mapSeed = seedParsed;

        // Load the match scene
        SceneManager.LoadScene("Match");
        SceneManager.LoadScene(1);
    }
}

