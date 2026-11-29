public abstract class Achievement
{
    public string id;
    public string name;
    public string description;
    public bool unlocked;
    public GameManager gameManager;

    public Achievement(string id, string name, string description, GameManager gameManager)
    {
        this.id = id;
        this.name = name;
        this.description = description;
        this.unlocked = false;
        this.gameManager = gameManager;
    }

    public abstract void checkCondition();

    protected void unlock()
    {
        if (!unlocked)
        {
            unlocked = true;
            gameManager.lastAchievement = name;
        }
    }

    public string toString(){
        string res = "";
        if(unlocked) res = name + " : ";
        else res = "??? :";
        res += description;
        return res;
    }
}