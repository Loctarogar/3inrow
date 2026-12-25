using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject hero;
    [SerializeField] private GameObject warlord;
    [SerializeField] private GameObject boardBacground;
    [SerializeField] private GameObject crystalBoard;
    private static int heroProtectionBonus;
    private static BattleStats battleStats;

    private SpriteRenderer heroRenderer;
    private SpriteRenderer warlordRenderer;

    // true - bohater, false - general
    public static Boolean isItHeroTurn = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        battleStats = new BattleStats();
        battleStats.SaveOriginalStats();

        heroProtectionBonus = 0;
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

    public static void RestoreBattleStats()
    {
        if (battleStats == null)
            return;

        battleStats.RestoreOriginalStats();
        battleStats = null;
        heroProtectionBonus = 0;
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
        isItHeroTurn = false;
        MakeMove();
    }

    public static void EndWarlordTurn()
    {
        ApplyWarlordAttack();
        isItHeroTurn = true;
        MakeMove();
    }
    // Update is called once per frame
    void Update()
    {
    }
}
