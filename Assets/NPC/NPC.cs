using System.Collections;
using UnityEngine.AI;
using System.Collections.Generic;
using UnityEngine;

public abstract class NPC : MonoBehaviour{
    // REF //////////////////////////////////////
    public GameManager gameManager;
    protected Animator animator;
    public Penguin player;
    protected NavMeshAgent navMeshAgent;
    protected List<Transform> targets;
    // SETTINGS /////////////////////////////////
    protected float navMeshRate = 20f; //Hz
    // VAR //////////////////////////////////////
    protected float lastNavMeshTime = 0f;
    public bool followPlayer = false;
    protected Transform target;
    /////////////////////////////////////////////


    protected void Awake(){
        animator = GetComponent<Animator>();
        animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    protected void getNewTarget(){
        int index = UnityEngine.Random.Range(0, targets.Count);
        target = targets[index];
    }

    protected bool arrivedToTarget(){
        return  !navMeshAgent.pathPending &&
                navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance &&
                (!navMeshAgent.hasPath || navMeshAgent.velocity.sqrMagnitude == 0f);
    }
}
