using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // REF //////////////////////////////////////
    public Penguin player;
    public GameObject targetsList;
    public List<Transform> targets;
    public AmongUsBackroom amongUs;
    public Student prefabNPC;
    public Student[] npcList;
    public List<Achievement> achievements;
    public List<Info> infos;
    public static Action<GlobalMessage> OnGlobalMessage;
    // STAT /////////////////////////////////////
    public int funStat;
    public int fearStat;
    public int nbNPCStat;
    public int nbButton;
    public string lastAchievement = "Penguin";
    // UI ///////////////////////////////////////
    // In Game UI
    public GameObject gameUI;
    public TextMeshProUGUI globalFunText;
    public TextMeshProUGUI globalFearText;
    public TextMeshProUGUI nbNPCText;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI infoText;
    public TextMeshProUGUI nbButtonText;
    public TextMeshProUGUI topInfo;
    // Pause UI
    public GameObject pauseMenu;
    public Button resumeButton;
    public Button helpButton;
    public Button restartButton;
    public Button quitButton;
    public TextMeshProUGUI achievementList;
    // Loose UI
    public GameObject LooseCanva;
    public Button resumeLooseButton;
    // Help UI
    public GameObject helpMenu;
    public Button backPauseMenu;
    public Button controlHelpButton;
    public Button gameplayHelpButton;
    public Button clueHelpButton;
    public TextMeshProUGUI help1Text;
    public TextMeshProUGUI help2Text;
    public TextMeshProUGUI helpTitle;
    //SETTINGS //////////////////////////////////
    public int nbNPC = 32;
    //VAR ///////////////////////////////////////
    public bool pause = false;
    public bool loose = false;
    public bool firstAttack = false;
    public bool allAchievementCompleted = false;
    public int nbEnter = 0;
    public bool newMessage=true;
    /////////////////////////////////////////////
    
    public enum GlobalMessage{Attack,SlideAttack,Jump, Screaming,Kill,Loose}

    void Awake()
    {
        npcList = new Student[nbNPC];
        foreach(Transform target in targetsList.GetComponentsInChildren<Transform>()){
            if (target == targetsList.transform) continue;
            targets.Add(target);
        }
        UnityEngine.Debug.Log("nb target load : " + targets.Count);
        initAchievementAndInfo();
        
    }

    void Start(){
        int count = 0;
        int index = 0;
        pauseMenu.SetActive(false);
        LooseCanva.SetActive(false);
        helpMenu.SetActive(false);
        while(count<nbNPC){
            
            
            Student newNPC = Instantiate(prefabNPC,targets[index].position,targets[index].rotation);
            newNPC.player = player;
            newNPC.gameManager=this;
            npcList[count] = newNPC;
            count+=1;
            index+=1;
            if(index==targets.Count) index = 0;
        }
        resumeButton.onClick.AddListener(onResumeButton);
        helpButton.onClick.AddListener(onHelpButton);
        restartButton.onClick.AddListener(onRestartButton);
        quitButton.onClick.AddListener(onQuitButton);
        resumeLooseButton.onClick.AddListener(onResumeLooseButton);

        backPauseMenu.onClick.AddListener(onBackPauseMenu);
        controlHelpButton.onClick.AddListener(onControlHelpButton);
        gameplayHelpButton.onClick.AddListener(onGameplayHelpButton);
        clueHelpButton.onClick.AddListener(onClueHelpButton);
        
    }

    void Update(){
        updateNPCStat();
        updateUI();
        gamSystemControl();
        achievementAndInfoManager();
    }

    void updateUI(){
        globalFunText.text = funStat + "%";
        globalFearText.text = fearStat + "%";
        nbNPCText.text = nbNPCStat.ToString();
        titleText.text = lastAchievement;
        nbButtonText.text = nbButton+"/3";
        if (!newMessage){
             infoText.text = "";
        }
    }

    void updateNPCStat(){
        nbNPCStat=0;
        int funStatTemp = 0;
        int fearStatTemp = 0;
        foreach(Student npc in npcList){
            if (npc.gameObject.activeInHierarchy){
                nbNPCStat+=1;
                funStatTemp += npc.getFun();
                fearStatTemp += npc.getFear();
            }
        }
        if(nbNPCStat>0){
            funStat = (int)(funStatTemp/20f*100f/nbNPCStat);
            fearStat = (int)(fearStatTemp/20f*100f/nbNPCStat);
        }
        else{
            funStat = 0;
            fearStat = 0;
        }
        
    }

    public void activeButton(){
        nbButton++;
        if(nbButton == 3){
            amongUs.disable();
            topInfo.text = "";
            UnityEngine.Debug.Log("WIN !");
        }
    }

    void gamSystemControl(){
        if (Input.GetKeyDown(KeyCode.Escape) && !loose){
            setPause();
        }
        if (Input.GetKeyDown(KeyCode.Return)){
            nbEnter += 1;
            newMessage = false;
        }
    }

    void setPause(){
        if(pause){
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            helpMenu.SetActive(false);
            Time.timeScale = 1f;
        }
        else{
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0.0001f; //si 0 les animations bug
        }
        pause = !pause;
        pauseMenu.SetActive(pause);
        gameUI.SetActive(!pause);
    }

    void reset(){
        Time.timeScale = 1f; //sinon Time ne semble pas bien se réinitialiser
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void eventManager(GlobalMessage action)
    {
        if(action == GlobalMessage.Loose){
            UnityEngine.Debug.Log("LOOSE !");
            LooseCanva.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            loose = true;
        }
    }

    void onResumeButton(){
        setPause();
    }
    void onHelpButton(){
        helpMenu.SetActive(true);
        pauseMenu.SetActive(false);
        onControlHelpButton(); //affichage par défaut
    }
    void onRestartButton(){
        reset();
    }

    void onQuitButton(){
        Application.Quit();
    }

    void onResumeLooseButton(){
        reset();
    }

    void onBackPauseMenu(){
        helpMenu.SetActive(false);
        pauseMenu.SetActive(true);
    }

    void onControlHelpButton(){
        helpTitle.text="Contrôle";
        help1Text.text=
        "Clavier :\n\n"+
        "Z : aller en avant\n"+
        "Q : aller à gauche\n"+
        "S : aller en arrière\n"+
        "D : aller à droite\n"+
        "Espace : sauter\n"+
        "Maj : glisser\n"+
        "Ctrl : marcher\n"+
        "N : Naruto mode\n"+
        "Echape : pause";

        help2Text.text=
        "Souris :\n\n"+
        "Déplacement de la souris : contrôle de la caméra\n"+
        "Clique gauche : attaquer\n"+
        "Clique droit : crier\n"+
        "Molette : zoom\n"+
        "\n"+
        "Note :\n\n"+
        "La direction de la caméra est la référence de déplacement du joueur, la caméra se recentre automatiquement après inactivité de la souris.";
    }
    void onGameplayHelpButton(){
        helpTitle.text="Objectif";
        help1Text.text=
        "Vous incarnez un manchot qu'une bande de fanatiques, le \"FC Pingouin\", a relaché à l'ISTIC.\n\n"+
        "Interagissez avec les étudiants de l'ISTIC pour faire varier leurs statistiques et débloquez des succès.\n\n"+
        "Explorez l'ISTIC, vous y trouverez peut-être quelque chose d'étrange.";
        help2Text.text=
        "Crier et sauter peut amuser les étudiants ou leur faire peur dans certaines conditions.\n\n"+
        "Attaquer en glissant fait 2 fois plus de dégâts.\n\n"+
        "Attaquer au niveau de la tête (en sautant par exemple) fait 10 fois plus de dégâts. (20 fois plus si en glissant -> one shot)";
    }
    void onClueHelpButton(){
        helpTitle.text="Indice";
        help1Text.text="1) Il y a quelque chose dans l'Amhpi P.\n\n";
        help2Text.text="2) Sous l'escalier du -1.\n\n"+
        "3) Activez les 3 boutons aux endroits indiqués sur la map de l'amphi P.";
        
    }

    void OnEnable(){
        GameManager.OnGlobalMessage += eventManager;
    }

    void OnDisable(){
        GameManager.OnGlobalMessage -= eventManager;
    }
    
    void initAchievementAndInfo(){
        achievements = new List<Achievement>();
        //fun
        achievements.Add(new StatAchievement("Funny","Funny Penguin","avoir 10% de fun",this,10,-1,-1,-1,-1,-1));
        achievements.Add(new StatAchievement("Hilarious","Hilarious Penguin","avoir 75% de fun",this,75,-1,-1,-1,-1,-1));
        achievements.Add(new StatAchievement("GofOfFun","God of fun Penguin","avoir 100% de fun",this,100,-1,-1,-1,-1,-1));
        //fear
        achievements.Add(new StatAchievement("Scary","Scary Penguin","avoir 10% de peur",this,-1,-1,10,-1,-1,-1));
        achievements.Add(new StatAchievement("Dangerous","Dangerous Penguin","avoir 75% de peur",this,-1,-1,75,-1,-1,-1));
        achievements.Add(new StatAchievement("Demon","Demon Penguin","avoir 100% de peur",this,-1,-1,100,-1,-1,-1));
        //kill :
        achievements.Add(new StatAchievement("Killer","Killer Penguin","tuer un étudiant",this,-1,-1,-1,-1,1,-1));
        achievements.Add(new StatAchievement("SerialKiller","Serial Killer Penguin","tuer 3 étudiants",this,-1,-1,-1,-1,3,-1));
        achievements.Add(new StatAchievement("DeathGod ","Death God Penguin","tuer tous les étudiants",this,-1,-1,-1,-1,nbNPC,-1));
    
        achievements.Add(new BackroomAchievement(this));

        achievements.Add(new UltimeAchievement(this));

        infos = new List<Info>();

        infos.Add(new Info(
            "Bienvenue dans Penguin Simulator !\n"+
            "(Appuyez sur 'Entrer' pour passer aux messages suivants)",
            () => true,
            this));
        infos.Add(new Info(
            "Utilisez ZQSD pour vous déplacer et la souris pour déplacer la caméra.\n"+
            "Vous pouvez utilisez Espace pour sauter, Maj pour glisser, et Ctrl pour marcher lentement.\n"+
            "Enfin clic gauche pour attaquer et clic droit pour crier",
            () => nbEnter==1,
            this));
        infos.Add(new Info(
            "Interagissez avec les étudiants (avec bonne ou mauvaise intention). Explorez l'ISTIC, vous y trouverez peut-être quelque chose d'étrange.",
            () => nbEnter==2,
            this));
        infos.Add(new Info(
            "Vous pouvez appuyer sur Échap pour mettre le jeu en pause. Vous pourrez voir les succès débloqués ainsi qu’une page d’aide.",
            () => nbEnter==3,
            this));
        infos.Add(new Info(
            "En attaquant en glissant, vous faites 2x plus de dégâts et en attaquant au niveau de la tête, vous faites 10 fois plus de dégâts ! (20 fois plus si au niveau de la tête et en glissant -> one shot)",
            () => firstAttack,
            this));
    }

    void achievementAndInfoManager(){
        string listStr= "";
        int test = 0;
        foreach(Achievement achievement in achievements){
            if(achievement.unlocked){
                test++;
            }
            else{
                achievement.checkCondition();
            }
            listStr+=achievement.toString()+"\n\n";
        }
        achievementList.text = listStr;
        allAchievementCompleted = test==(achievements.Count-1);
        if (allAchievementCompleted){
            topInfo.text = "100% fini !";
        }
        

        foreach(Info info in infos){
            info.checkCondition();
        }
    }

}
