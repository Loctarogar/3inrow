using System;
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class HeroData
{
    public string heroName;
    public string heroDescription;
    public int heroHealth;
    public int heroMaxHealth;
    public int heroAttack;
    public int heroDamage;
    public int heroMagic;
    public int heroProtection;
    public int heroMaxProtection;
    public string heroCountry;
    public int campaignStage = 1;
    public string currentBattle;

    public List<string> completedBattles = new List<string>();

    public static HeroData instance;

    public Sprite heroImage;
}