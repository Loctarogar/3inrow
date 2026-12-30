using System;
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class WarlordData
{
    public enum WarlordBehaviourProfile
    {
        Aggressive,
        Defensive,
        Tactical,
        Controller
    }
    public string warlordName;
    public string warlordCountry;
    public string warlordCity;
    public int warlordHealth;
    public int warlordMaxHealth;
    public int warlordAttack;
    public int warlordMagic;
    public int warlordProtection;
    public int warlordMaxProtection;
    public List<string> specialAbilities = new List<string>();
    public static WarlordData instance;
    public Sprite warlordImage;

    public WarlordBehaviourProfile BehaviourProfile;
}