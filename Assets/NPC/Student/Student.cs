using System;
using UnityEngine.AI;
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class Student : NPC
{
    //REF ///////////////////////////////////////
    public GameObject[] models;
    public Transform modelRoot;
    private CapsuleCollider capsuleHitBox;
    private CapsuleCollider bodyHitBox;
    private SphereCollider headHitBox;
    public GameObject canva;
    public TextMeshProUGUI  damageLvlText;
    public TextMeshProUGUI  funLvlText;
    public TextMeshProUGUI  fearLvlText;
    //3D & ANIMATION REF ////////////////////////
    private float scale = 1f;
    private float modelSize = 1.80f;
    public float walkSpeed = 1.85f;
    public float runSpeed = 4.0f;
    private float animationWalkSpeed = 1.85f;
    private float animationRunSpeed = 7.0f;
    //STAT //////////////////////////////////////
    public float size = 1.80f;
    private int damage = 20;
    private int fun = 0;
    private int fear = 0;
    //VAR ///////////////////////////////////////
    private float speed = 0.0f;
    private bool running = true;
    private bool walking = false;
    private float last_regen = 0f;
    /////////////////////////////////////////////

    void Awake()
    {
        base.Awake();
        navMeshRate = 6f;
        navMeshAgent.speed = walkSpeed;
        SpawnModel();
    }

    // Start is called before the first frame update
    void Start(){
        scale = (float)((float)size/(float)modelSize);
        transform.localScale = new Vector3(scale, scale, scale);
        runSpeed = runSpeed * scale;
        animationRunSpeed = animationRunSpeed * scale;
        walkSpeed = walkSpeed * scale;
        animationWalkSpeed = animationWalkSpeed * scale;
        capsuleHitBox = GetComponent<CapsuleCollider>();
        bodyHitBox = modelRoot.GetComponent<CapsuleCollider>(); 
        headHitBox = modelRoot.GetComponent<SphereCollider>();
        targets = gameManager.targets;
        getNewTarget();
        navMeshAgent.SetDestination(target.position);
    }

    // Update is called once per frame
    void Update()
    {
        bool stop = gameManager.pause || gameManager.loose;
        navMeshAgent.isStopped = stop;
        if(stop){
            animator.speed = 0f;
            return;
        }
        else animator.speed = 1f;
        

        control();
        speed = navMeshAgent.velocity.magnitude;
        walking = speed > 0.1f;

        if(running){
            navMeshAgent.speed = runSpeed;
        }
        else{
            navMeshAgent.speed = walkSpeed;
        }

        animator.SetFloat("walkingCoef",speed/animationWalkSpeed);
        animator.SetFloat("runningCoef",speed/animationRunSpeed);

        animator.SetBool("running", running && (speed>walkSpeed+(runSpeed - walkSpeed)/2));
        animator.SetBool("walking", walking);
        regen();
        statDisplay();
    }

    public int getFun(){
        return fun;
    }

    public int getFear(){
        return fear;
    }

    void control(){
        float distance = Vector3.Distance(transform.position,player.transform.position);

        if(distance<8 && fear<5){
            followPlayer = true;
            if(fun>10){
                running = true;
            }
            else running = false;

            if(Time.time - lastNavMeshTime > 1f/navMeshRate){
                lastNavMeshTime = Time.time;
                navMeshAgent.SetDestination(player.transform.position);
            }
        }
        else{ //si peur du joueur ou joueur non en vue
            if(followPlayer){
                followPlayer = false;
                navMeshAgent.SetDestination(target.position);
            }

            running = distance<10 && fear >= 10;

            if(arrivedToTarget()){
                getNewTarget();
                navMeshAgent.SetDestination(target.position);
            }
        }

        if(damage==0){
            GameManager.OnGlobalMessage?.Invoke(GameManager.GlobalMessage.Kill);
            gameObject.SetActive(false); //kill
        }
    }


    void regen(){
        if(Time.time - last_regen > 10)
        {
            last_regen = Time.time;
            addDamage(1);
        }
    }

    void LateUpdate(){
        canva.transform.forward = Camera.main.transform.forward;
    }

    void SpawnModel()
    {
        int index = UnityEngine.Random.Range(0, models.Length);

        GameObject model = Instantiate(models[index], modelRoot);

        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation = Quaternion.identity;

        Animator modelAnimator = model.GetComponent<Animator>();
        animator.avatar = modelAnimator.avatar;

        float min = 1.65f;
        float max = 1.95f;
        if (index == 0)
        {
            min = 1.5f;
            max = 1.80f;
        }
        size = UnityEngine.Random.Range(min,max);
    }

    void eventManager(GameManager.GlobalMessage action){
        float distanceXZ = Vector3.Distance(
            new Vector3(transform.position.x, 0f, transform.position.z),
            new Vector3(player.transform.position.x,0f,player.transform.position.z)
        );
        float distanceY = player.transform.position.y - transform.position.y;

        float distance = Vector3.Distance(transform.position,player.transform.position);
        if(distance<8 && distanceY>-0.5 && distanceY< size+0.5){
            switch(action){
                case GameManager.GlobalMessage.SlideAttack:
                    if (isPlayerHit()){
                        if (isHeadShot()){
                            addDamage(-20);
                        }
                        else{
                            addDamage(-2);
                            addFear(2);
                            gameManager.firstAttack = true;
                        }
                    }
                    break;
                case GameManager.GlobalMessage.Attack:
                    if(isPlayerHit()){
                        gameManager.firstAttack = true;
                        if (isHeadShot()){
                            fear = 20;
                            fun = 0;
                            addDamage(-10);
                            
                        }
                        else getHit();
                    }
                    break;
                case GameManager.GlobalMessage.Jump:
                    seeJump(distanceXZ);
                    break;
                case GameManager.GlobalMessage.Screaming:
                    hearsScream(distance);
                    break;
                case GameManager.GlobalMessage.Kill:
                    fear = 20;
                    fun = 0;
                    break;
            }
            
        }
    }

    void getHit(){
        addDamage(-1);
        if(damage>18){
            if (fun == 0 && fear == 0){
                addFear(1);
            }
            else{
                if(fear == 0){
                    addFun(1);
                }
                else addFear(1);
            }
        }
        else{
            int val = (int)(0.5f*(20-damage));
            addFear(val);
            addFun(-val);
        }
    }

    void seeJump(float distanceXZ){
        if (distanceXZ >= 1f){
            addFun(1);
            if(fun>5){
                addFear(-1);
            }
        }
        else{
            if(damage==0){
                addFun(1);
            }
            else{
                addFear(1);
                
            }

        }
    }

    void hearsScream(float distance){
        if (distance < 1){
            if (damage < 15){
                addFear(2);
            }
            else addFear(1);
        }
        else{
            if (damage < 15 || fear > 10){
                addFear(1);
                addFun(-1);
            }
            else{
                addFun(1);
                addFear(-1);
            }
        }
    }

    void addFear(int val){
        fear += val;
        if(fear<0) fear = 0;
        else if(fear>20) fear = 20;
    }
    void addFun(int val){
        fun += val;
        if(fun<0) fun = 0;
        else if(fun>20) fun = 20;
    }
    void addDamage(int val){
        damage += val;
        if(damage<0) damage = 0;
        else if(damage>20) damage = 20;
    }
    
    void statDisplay(){
        damageLvlText.text = lvlToString(damage);
        funLvlText.text = lvlToString(fun);
        fearLvlText.text = lvlToString(fear);
    }

    String lvlToString(int val){
        String res = "";
        
        for(int i = 0; i<val; i++){
            res += "|";
        }
        return res;
    }

    bool isPlayerHit(){
        RaycastHit hit;
        return bodyHitBox.Raycast(player.ray, out hit, Mathf.Infinity);
    }

    bool isHeadShot(){
        RaycastHit hit;
        return headHitBox.Raycast(player.ray, out hit, Mathf.Infinity);
    }



    void OnEnable(){
        GameManager.OnGlobalMessage += eventManager;
    }

    void OnDisable(){
        GameManager.OnGlobalMessage -= eventManager;
    }

}
