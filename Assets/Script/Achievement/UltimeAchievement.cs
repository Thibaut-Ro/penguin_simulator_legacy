public class UltimeAchievement : Achievement
{


    public UltimeAchievement(GameManager gameManager)
    : base("UltimeAchievement","God of Penguins", "Terminer tous les succès", gameManager)
    {}

    public override void checkCondition()
    {
        if(gameManager.allAchievementCompleted){
            unlock();
        }
    }
}