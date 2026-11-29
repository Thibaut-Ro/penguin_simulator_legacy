public class BackroomAchievement : Achievement
{


    public BackroomAchievement(GameManager gameManager)
    : base("backroom","Héro des backrooms", "activez les 3 boutons des backrooms", gameManager)
    {}

    public override void checkCondition(){
        if(gameManager.nbButton==3){
            unlock();
        }
    }
}