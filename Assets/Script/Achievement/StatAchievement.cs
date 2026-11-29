public class StatAchievement : Achievement
{
    float funTargetMin;
    float fearTargetMin;
    int killTargetMin;

    float funTargetMax;
    float fearTargetMax;
    int killTargetMax;

    public StatAchievement(string id, string name, string description,GameManager gameManager,int funTargetMin, int funTargetMax, int fearTargetMin, int fearTargetMax, int killTargetMin, int killTargetMax)
    : base(id, name, description, gameManager)
    {
        this.funTargetMin = funTargetMin;
        this.fearTargetMin = fearTargetMin;
        this.killTargetMin = killTargetMin;

        this.funTargetMax = funTargetMax;
        this.fearTargetMax = fearTargetMax;
        this.killTargetMax = killTargetMax;
    }

    public override void checkCondition()
    {
        int nbKill = gameManager.nbNPC - gameManager.nbNPCStat;
        if (
            (gameManager.funStat >= funTargetMin || funTargetMin<0)  &&
            (gameManager.fearStat >= fearTargetMin || fearTargetMin<0) &&
            (nbKill >= killTargetMin || killTargetMin<0) &&
            (gameManager.funStat <= funTargetMax || funTargetMax<0) &&
            (gameManager.fearStat <= fearTargetMax || fearTargetMax<0) &&
            (nbKill <= killTargetMax || killTargetMax<0)
        
        ){
            unlock();
        }
    }
}