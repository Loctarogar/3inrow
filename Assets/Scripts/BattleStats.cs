public class BattleStats
{
    private int originalHeroHealth;
    private int originalWarlordHealth;

    public void SaveOriginalStats()
    {
        originalHeroHealth = HeroData.instance.heroHealth;
        originalWarlordHealth = WarlordData.instance.warlordHealth;
    }

    public void RestoreOriginalStats()
    {
        HeroData.instance.heroHealth = originalHeroHealth;
        WarlordData.instance.warlordHealth = originalWarlordHealth;
    }
}
