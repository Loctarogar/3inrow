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

        foreach (Transform child in cityMarkersParent)
        {
            if(IsBattleCompleted(child.name))
            {
                child.GetComponent<Image>().sprite = conqueredSprite;
            }


            // może lepiej sprawdzać jaki jest campaignStage i 
            // sprawdzać miasta według campaignStage?
            // jeżeli campaignStage = 1 to tylko stolica dostępna
            // a wszystkie inne miasta niedostępne.
            // gdyż campaignStage = 4 to trzeba dla miast z campaignStage 1,2 oraz 3
            // ustawić conqueredSprite. dla campaignStage 4 sprawdzić requiresOrder, jeżeli true
            // to pobrać listę miast i dla każdego miasta sprawdzać walki czy są wygrane. każdą wygraną walkę
            // zmieniać sprite. jeżeli dla któregoś miasta nie wszystkie walki wygrane to dla następnuch miast 
            // ustalić sprity na unavailableSprite. i dla następnych campaignStage też. taka
            // wielopoziomowa pętla

            if (!IsBattleCompleted(child.name))
            {
                // pobrać campaignStage oraz heroCountry z HeroData
                // wybrać miasta dla campaignStage oraz requiresOrder
                // if requiresOrder to dla każdego miasta z listy sprawdzać czy wszystkie walki wygrane
                // dla wygranych zmieniać sprite na conqueredSprite
                // jeżeli dla pierwszego miasta nie wszystkie walki wygrane to dla następnych miast ustalić
                // sprity na unavailableSprite
            }


        }





        //
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
