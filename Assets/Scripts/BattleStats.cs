public class BattleStats
{
    private HeroData originalHero;
    private WarlordData originalWarlord;

    public void SaveOriginalStats()
    {
        originalHero = HeroData.instance;
        originalWarlord = WarlordData.instance;

        HeroData.instance = (HeroData)HeroData.instance.MemberwiseClone();
        WarlordData.instance = (WarlordData)WarlordData.instance.MemberwiseClone();
    }

    public void RestoreOriginalStats()
    {
        HeroData.instance = originalHero;
        WarlordData.instance = originalWarlord;
    }
}