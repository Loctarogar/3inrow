using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CampaingManager : MonoBehaviour
{
    [Header("City Markers")]
    [SerializeField] private Transform cityMarkersParent;
    [SerializeField] private Sprite availableSprite;
    [SerializeField] private Sprite conqueredSprite;
    [SerializeField] private Sprite unavailableSprite;

    [Header("Campaign References")]
    [SerializeField] private MechanisCampaign mechanisCampaign;
    [SerializeField] private EldoriaCampaign eldoriaCampaign;
    public CampaignStage[] ActiveStages { get; private set; }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        InitializeCampaign();
        UpdateCityMarkers();
    }

    public bool IsBattleCompleted(string markerName)
    {
        return HeroData.instance.completedBattles.Contains(markerName);
    }

    public void InitializeCampaign()
    {
        if (HeroData.instance == null)
        {
            Debug.LogError("HeroData.instance is null");
            return;
        }

        switch (HeroData.instance.heroCountry)
        {
            case "Mechanis":
                if (mechanisCampaign == null)
                {
                    Debug.LogError("MechanisCampaign reference is missing");
                    return;
                }

                ActiveStages = mechanisCampaign.stages;
                break;

            case "Eldoria":
                if (eldoriaCampaign == null)
                {
                    Debug.LogError("EldoriaCampaign reference is missing");
                    return;
                }

                ActiveStages = eldoriaCampaign.stages;
                break;

            default:
                Debug.LogError("Uncknown hero country");
                return;
        }

        Debug.Log("Campaign initialized: " + HeroData.instance.heroCountry + "Stages: " + ActiveStages.Length);
    }

    public void UpdateCityMarkers()
    {
        if (HeroData.instance == null || ActiveStages == null ||
        cityMarkersParent == null)
        {
            Debug.LogError("Missing campaign or marker references.");
            return;
        }


        List<string> completedBattles = HeroData.instance.completedBattles;
        int campaignStage = HeroData.instance.campaignStage;
        string heroCountry = HeroData.instance.heroCountry;

        List<Image> cityMarkers = new List<Image>();

        // Zmiana etapów kampanii:
        // każdy raz po przejściu do mapy sprawdzać jaki jest etap kampanii w HeroData
        // z CampaignStage pobierać listę miast dla danego etapu i sprawdzać czy wszystkie miasta 
        // wygrane. jeżeli tak to zmieniać etap kampanii na następny. 
        // 
        // Zmiana ikonek miast:
        // po sprawdzeniu etapu kampanii ustawiane odpowiednie ikonki miast. ustawienie odbywa się w 3 etapy :
        // 1. dla wszystkich poprzednich etapów gry (jeżeli są) pobierane nazwy miast i ustawiane jako conqueredSprite.
        // 2. dla bieżącego etapu sprawdzane jest czy requiresOrder = true. jeżeli tak to dla każdego miasta sprawdzane
        //    walki po kolei jakie są wygrane, dla takich ustawiano conqueredSprite. pierwsza walka która nie jest wygrana 
        //    jest ustawiana jako availableSprite. wszystkie następne dla tego etapu gry ustawiane jako unavailableSprite.
        //    jeżeli requiresOrder = false to dla każdego miasta sprawdzane
        //    walki po kolei jakie są wygrane, dla takich ustawiano conqueredSprite. a dla reszty availableSprite
        // 3. dla reszty etapów gry pobierane nazwy miast i ustawiane jako unavailableSprite.
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
