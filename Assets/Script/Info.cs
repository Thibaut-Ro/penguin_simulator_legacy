using System;

public class Info
{
    public string text;
    private Func<bool> cond;
    public GameManager gameManager;
    
    public bool unlocked = false;

    public Info(string text,Func<bool> cond, GameManager gameManager)
    {
        this.text = text;
        this.cond = cond;
        this.gameManager = gameManager;
    }

    public void checkCondition(){
        if (cond()){
            unlock();
        }
    }

    protected void unlock(){
        if (!unlocked){
            unlocked = true;
            gameManager.infoText.text = text;
            gameManager.newMessage=true;
        }
    }
}