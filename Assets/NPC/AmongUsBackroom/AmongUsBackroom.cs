using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using System;

public class AmongUsBackroom : NPC
{
    // REF //////////////////////////////////////
    public GameObject targetsList;
    public GameObject safeZone;
    private AudioSource soundEffect;
    public AudioSource footsteps;
    // SETTIGNS /////////////////////////////////
    public float walkSpeed = 4f;
    // VAR //////////////////////////////////////
    float lastSee = -999f;
    private bool active = true;
    /////////////////////////////////////////////

    void Awake(){
        base.Awake();
        targets = new List<Transform>();
        foreach(Transform target in targetsList.GetComponentsInChildren<Transform>(true)){
            if (target != targetsList.transform){
                targets.Add(target);
            }
        }
        UnityEngine.Debug.Log("nb backrooms target load : " + targets.Count);
        soundEffect = GetComponent<AudioSource>(); 
    }


    void Start()
    {
        getNewTarget();
        navMeshAgent.SetDestination(target.position);
        footsteps.loop = true;
        footsteps.Play();
    }

    void Update()
    { 
        bool stop = gameManager.pause || gameManager.loose;
        navMeshAgent.isStopped = stop;
        if(stop){
            animator.speed = 0f;
            soundEffect.Pause();
            footsteps.Pause();
            return;
        }
        else{
            animator.speed = 1f;
            soundEffect.UnPause();
            footsteps.UnPause();
        }
        
        control();

    }

    public void disable(){
        active = false;
        gameObject.SetActive(false);
    }

    public bool isActive(){
        return active;
    }

    void control(){
        float distance = Vector3.Distance(transform.position,player.transform.position);
        if(knowWherIsPlayer(distance)){
            navMeshAgent.speed = player.getSlideSpeed()*1.1f;
            if(Time.time - lastNavMeshTime > 1f/navMeshRate){
                lastNavMeshTime = Time.time;
                navMeshAgent.SetDestination(player.transform.position);
            }
            if (!followPlayer){
                soundEffect.Play();
            }
            followPlayer = true;
            if (distance < 1.5f && canSeePlayer(distance)){ 
                GameManager.OnGlobalMessage?.Invoke(GameManager.GlobalMessage.Loose);
                footsteps.Stop();
            }
        }
        else{
            if(followPlayer){
                gameManager.topInfo.text = "";
                soundEffect.Stop();
                followPlayer = false;
                navMeshAgent.SetDestination(target.position);
                navMeshAgent.speed = walkSpeed;
            }
            if(arrivedToTarget()){
                getNewTarget();
                navMeshAgent.SetDestination(target.position);
            }
        }
    }

    bool canSeePlayer(float distance){
        if(distance<40){
            Vector3 direction = player.transform.position - transform.position;
            RaycastHit hit;
            Debug.DrawRay(transform.position + Vector3.up * 1f, direction, Color.red);
            bool res = !Physics.Raycast(transform.position + Vector3.up * 1f, direction.normalized, out hit, direction.magnitude);
            return res;
        }
        return false;
    }

    bool knowWherIsPlayer(float distance){
        bool res = false;
        res = canSeePlayer(distance);
        if(res){
            lastSee = Time.time;
            gameManager.topInfo.text = "RUN !";
        }
        else{
            if(Time.time - lastSee < 3f && !player.inSafeZone()){
                gameManager.topInfo.text = Math.Round(3- Time.time + lastSee,1).ToString()+"s";
                res = true;
            }
            else{
                if(player.inSafeZone()){
                    lastSee = 0f;
                }
                gameManager.topInfo.text = "";
            }
        }
        return res;
    }

    void OnEnable()
    {
        footsteps.Play();
    }
}
