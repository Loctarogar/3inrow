using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject hero;
    [SerializeField] private GameObject warlord;
    [SerializeField] private GameObject boardBacground;
    [SerializeField] private GameObject crystalBoard;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private Image heroHealthFill;
    [SerializeField] private Image warlordHealthFill;
    [SerializeField] private Sprite eldoriaEndTurnScreen;
    [SerializeField] private Sprite mechanisEndTurnScreen;
    [SerializeField] private Image victoryImage;
    [SerializeField] private Image defeatImage;
    [SerializeField] private TMP_Text victoryText;
    [SerializeField] private TMP_Text defeatText;

    private static int heroProtectionBonus;
    public static bool battleEnded;

    private SpriteRenderer heroRenderer;
    private SpriteRenderer warlordRenderer;

    // true - bohater, false - general
    public static Boolean isItHeroTurn = true;

    void Start()
    {
        heroProtectionBonus = 0;
        battleEnded = false;

        if (hero != null)
        {
            heroRenderer = hero.GetComponent<SpriteRenderer>();
            if (HeroData.instance != null)
            {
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

    private void CheckBattleEnd()
    {
        if (battleEnded)
            return;

        if (WarlordData.instance.warlordHealth <= 0)
        {
            battleEnded = true;
            ShowBattleEndScreen(true);
        }
        else if (HeroData.instance.heroHealth <= 0)
        {
            battleEnded = true;
            ShowBattleEndScreen(false);
        }
    }

    private void ShowBattleEndScreen(bool victory)
    {
        Sprite endTurnScreen = HeroData.instance.heroCountry == "Eldoria"
            ? eldoriaEndTurnScreen
            : mechanisEndTurnScreen;

        if (victory)
        {
            if (victoryImage != null)
                victoryImage.sprite = endTurnScreen;

            if (victoryText != null)
                victoryText.text = "Zwycięstwo";

            if (victoryPanel != null)
                victoryPanel.SetActive(true);
        }
        else
        {
            if (defeatImage != null)
                defeatImage.sprite = endTurnScreen;

            if (defeatText != null)
                defeatText.text = "Porażka";

            if (defeatPanel != null)
                defeatPanel.SetActive(true);
        }
    }

    public void ReturnToWorldMap()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("WorldMapScene");
    }

    void Update()
    {
        if (HeroData.instance == null || WarlordData.instance == null)
            return;

        if (HeroData.instance.heroHealth <= 0 ||
            WarlordData.instance.warlordHealth <= 0)
        {
            CheckBattleEnd();
            return;
        }

        if (heroHealthFill != null)
        {
            heroHealthFill.fillAmount = Mathf.Clamp01(
                (float)HeroData.instance.heroHealth / HeroData.instance.heroMaxHealth
            );
        }

        if (warlordHealthFill != null)
        {
            warlordHealthFill.fillAmount = Mathf.Clamp01(
                (float)WarlordData.instance.warlordHealth /
                WarlordData.instance.warlordMaxHealth
            );
        }
    }
}
