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

        bool previousStagesCompleted = true;

        foreach (CampaignStage stage in ActiveStages)
        {
            bool previousCitiesCompleted = true;
            bool stageCompleted = true;

            foreach (string city in stage.cities)
            {
                List<Image> cityMarkers = new List<Image>();

                foreach (Transform marker in cityMarkersParent)
                {
                    if (marker.name.Contains(HeroData.instance.heroCountry + city))
                    {
                        Image image = marker.GetComponent<Image>();

                        if (image != null)
                            cityMarkers.Add(image);
                    }
                }

                cityMarkers.Sort((a, b) =>
                    string.CompareOrdinal(a.name, b.name));

                bool cityCompleted = cityMarkers.Count > 0;
                bool nextBattleAvailable = true;

                foreach (Image marker in cityMarkers)
                {
                    bool completed = IsBattleCompleted(marker.name);

                    if (completed)
                    {
                        marker.sprite = conqueredSprite;
                    }
                    else
                    {
                        cityCompleted = false;

                        bool cityAvailable =
                            previousStagesCompleted &&
                            (!stage.requiresOrder || previousCitiesCompleted);

                        if (cityAvailable && nextBattleAvailable)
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
                    stageCompleted = false;

                if (!cityCompleted)
                    previousCitiesCompleted = false;
            }

            if (!stageCompleted)
                previousStagesCompleted = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
