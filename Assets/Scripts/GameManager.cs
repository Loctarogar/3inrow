using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject hero;
    [SerializeField] private GameObject warlord;
    [SerializeField] private GameObject boardBacground;
    [SerializeField] private GameObject crystalBoard;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;
    private static int heroProtectionBonus;
    public static bool battleEnded;
    private string heroStatsJson;
    private string warlordStatsJson;

    private SpriteRenderer heroRenderer;
    private SpriteRenderer warlordRenderer;

    // true - bohater, false - general
    public static Boolean isItHeroTurn = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (HeroData.instance != null)
            heroStatsJson = JsonUtility.ToJson(HeroData.instance);

        if (WarlordData.instance != null)
            warlordStatsJson = JsonUtility.ToJson(WarlordData.instance);

        heroProtectionBonus = 0;
        battleEnded = false;
        if (hero != null)
        {
            heroRenderer = hero.GetComponent<SpriteRenderer>();
            if(HeroData.instance != null)
            {
                //heroRenderer.sprite = FindFirstObjectByType<HeroSelectionController>().GetHeroSprite(HeroData.instance.heroName);
                heroRenderer.sprite = HeroData.instance.heroImage;
                hero.SetActive(true);
            }
        }

        if (warlord != null && WarlordData.instance != null)
        {
            warlordRenderer = warlord.GetComponent<SpriteRenderer>();
            warlordRenderer.sprite = WarlordData.instance.warlordImage;
            warlord.SetActive(true);
        }

        if (boardBacground != null)
            boardBacground.SetActive(true);

        if (crystalBoard != null)
            crystalBoard.SetActive(true);
    }

    public static void MakeMove()
    {
        if (battleEnded)
            return;

        switch (isItHeroTurn)
        {
            case true:
                Debug.Log("hero move");
                HeroTurn();
                break;
            case false:
                Debug.Log("warlord move");
                WarlordTurn();
                break;
        }
    }

    public static void HeroTurn()
    {

    }


    public static void AddHeroProtection(int protection)
    {
        heroProtectionBonus += protection;
    }
    public static void ApplyHeroAttack(int bonusAttack)
    {
        int totalAttack = HeroData.instance.heroAttack + bonusAttack;
        int finalDamage = Mathf.Max(0, totalAttack - WarlordData.instance.warlordProtection);
        WarlordData.instance.warlordHealth -= finalDamage;

        FindFirstObjectByType<GameManager>().CheckBattleEnd();
    }

    public static void ApplyHeroHealing(int healing)
    {
        HeroData.instance.heroHealth += healing;
    }

    public static void ApplyWarlordAttack()
    {
        int totalHeroProtection = HeroData.instance.heroProtection + heroProtectionBonus;
        int finalDamage = Mathf.Max(0, WarlordData.instance.warlordAttack - totalHeroProtection);
        HeroData.instance.heroHealth -= finalDamage;

        FindFirstObjectByType<GameManager>().CheckBattleEnd();
    }

    public static void WarlordTurn()
    {
        Debug.Log("WarlordTurn: START");
        BoardManager boardManager = FindFirstObjectByType<BoardManager>();
        if (boardManager == null)
        {
            Debug.LogError("WarlordTurn: BoardManager NOT FOUND");
            return;
        }

        Debug.Log("WarlordTurn: BoardManager FOUND");
        boardManager.StartCoroutine(boardManager.WarlordMove());
    }

    public static void EndHeroTurn()
    {
        if (battleEnded)
            return;

        isItHeroTurn = false;
        MakeMove();
    }

    public static void EndWarlordTurn()
    {
        if (battleEnded)
            return;

        ApplyWarlordAttack();

        if (battleEnded)
            return;

        isItHeroTurn = true;
        MakeMove();
    }

    public void RestoreBattleStats()
    {
        if (HeroData.instance != null && !string.IsNullOrEmpty(heroStatsJson))
            JsonUtility.FromJsonOverwrite(heroStatsJson, HeroData.instance);

        if (WarlordData.instance != null && !string.IsNullOrEmpty(warlordStatsJson))
            JsonUtility.FromJsonOverwrite(warlordStatsJson, WarlordData.instance);

        heroProtectionBonus = 0;
    }

    private void CheckBattleEnd()
    {
        if (battleEnded)
            return;

        if (WarlordData.instance.warlordHealth <= 0)
        {
            battleEnded = true;
            RestoreBattleStats();

            if (victoryPanel != null)
                victoryPanel.SetActive(true);
        }
        else if (HeroData.instance.heroHealth <= 0)
        {
            battleEnded = true;
            RestoreBattleStats();

            if (defeatPanel != null)
                defeatPanel.SetActive(true);
        }
    }
    public void ReturnToWorldMap()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("WorldMapScene");
    }
    // Update is called once per frame
    void Update()
    {
    }
}
