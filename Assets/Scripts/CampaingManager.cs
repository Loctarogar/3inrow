using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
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
    [SerializeField] private WarlordSelectionController warlordSelectionController;
    public CampaignStage[] ActiveStages { get; private set; }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        InitializeCampaign();
        CheckCampaignStage();
        UpdateCityMarkers();
    }

    public bool IsBattleCompleted(string markerName)
    {
        return HeroData.instance.completedBattles.Contains(markerName);
    }

    public List<Transform> GetCityMarkers(string cityMarkerName)
    {
        List<Transform> cityMarkers = new List<Transform>();
        foreach (Transform marker in cityMarkersParent)
        { 
            if (marker.gameObject.name.Contains(cityMarkerName) )
            {
                cityMarkers.Add(marker);
            }
        }

        cityMarkers.Sort((a, b) => a.name.CompareTo(b.name));

        return cityMarkers;
    }

    public bool IsBattleAvailable(Transform marker)
    {
        return marker.GetComponent<Image>().sprite == availableSprite;
    }

    public Transform GetFirstAvailableFight(List<Transform> cityMarkers)
    {
        foreach (Transform marker in cityMarkers)
        { 
            if(IsBattleAvailable(marker))
            {
                return marker;
            }
        }

        return null;
    }

    private void SetCurrentWarlord(string cityName)
    {
        if (warlordSelectionController == null)
        {
            Debug.Log("warlord is null");
            return;
        }

        WarlordData[] warlords = HeroData.instance.heroCountry == "Eldoria"
            ? warlordSelectionController.mechanisWarlords
            : warlordSelectionController.eldoriaWarlords;

        foreach (WarlordData warlord in warlords)
        {
            if (warlord.warlordCity == cityName)
            {
                WarlordData.instance = warlord;
                Debug.Log("warlord selected" + warlord.warlordName);
                return;
            }
        }

        Debug.Log("warlord not found");
    }

    public void GetFightOnClick(UnityEngine.GameObject city)
    {
        List<Transform> cityMarkers = GetCityMarkers(city.name);
        Transform cityMarker = GetFirstAvailableFight(cityMarkers);

        if(cityMarker != null)
        {
        HeroData.instance.currentBattle = cityMarker.name;
        SetCurrentWarlord(city.name);
        SceneManager.LoadScene("BattleScene");
        }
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
    public void UpdateCityMarkers()
    {
        if (HeroData.instance == null || ActiveStages == null ||
            cityMarkersParent == null)
        {
            Debug.LogError("Missing campaign or marker references.");
            return;
        }

        int campaignStage = HeroData.instance.campaignStage;

        if (campaignStage < 1 || campaignStage > ActiveStages.Length)
        {
            Debug.LogError("Invalid campaign stage: " + campaignStage);
            return;
        }

        for (int i = 0; i < ActiveStages.Length; i++)
        {
            CampaignStage stage = ActiveStages[i];

            bool isPreviousStage = i < campaignStage - 1;
            bool isCurrentStage = i == campaignStage - 1;

            bool previousCitiesCompleted = true;

            foreach (string city in stage.cities)
            {
                List<Image> cityMarkers = new List<Image>();

                foreach (Transform marker in cityMarkersParent)
                {
                    if (marker.name.Contains(city))
                    {
                        Image image = marker.GetComponent<Image>();

                        if (image != null)
                            cityMarkers.Add(image);
                    }
                }

                if (cityMarkers.Count == 0)
                {
                    Debug.LogError("No markers found for city: " + city);
                    previousCitiesCompleted = false;
                    continue;
                }

                // 1. Poprzednie etapy kampanii
                if (isPreviousStage)
                {
                    foreach (Image marker in cityMarkers)
                    {
                        marker.sprite = conqueredSprite;
                    }

                    continue;
                }

                // 3. Przyszłe etapy kampanii
                if (!isCurrentStage)
                {
                    foreach (Image marker in cityMarkers)
                    {
                        marker.sprite = unavailableSprite;
                    }

                    continue;
                }

                // 2. Bieżący etap kampanii
                bool cityCompleted = true;
                bool nextBattleAvailable = true;

                foreach (Image marker in cityMarkers)
                {
                    if (IsBattleCompleted(marker.name))
                    {
                        marker.sprite = conqueredSprite;
                    }
                    else
                    {
                        cityCompleted = false;

                        if (!stage.requiresOrder)
                        {
                            marker.sprite = availableSprite;
                        }
                        else if (previousCitiesCompleted && nextBattleAvailable)
                        {
                            marker.sprite = availableSprite;
                            nextBattleAvailable = false;
                        }
                        else
                        {
                            marker.sprite = unavailableSprite;
                        }
                    }
                }

                if (!cityCompleted)
                    previousCitiesCompleted = false;
            }
        }
    }


    public void CheckCampaignStage()
    {
        CampaignStage stage = ActiveStages[HeroData.instance.campaignStage - 1];

        foreach (string city in stage.cities)
        {
            bool cityHasMarkers = false;

            foreach (Transform marker in cityMarkersParent)
            {
                if (!marker.name.Contains(city))
                    continue;

                cityHasMarkers = true;

                if (!IsBattleCompleted(marker.name))
                    return;
            }

            if (!cityHasMarkers)
            {
                Debug.LogError("No markers found for city: " + city);
                return;
            }
        }

        if (HeroData.instance.campaignStage < ActiveStages.Length)
        {
            HeroData.instance.campaignStage++;

            Debug.Log("Campaign stage increased to: " +
                      HeroData.instance.campaignStage);
        }
        else
        {
            Debug.Log("Final campaign stage completed.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
