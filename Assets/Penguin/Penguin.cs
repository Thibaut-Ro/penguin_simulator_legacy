using System;
using UnityEngine;


public class Penguin : MonoBehaviour
{
    //REFERENCES /////////////////////////////////////
    public GameManager gameManager;
    public Transform cameraTransform;
    private Animator animator;
    //private Rigidbody rb;
    private CharacterController controller;
    private SphereCollider collider2;
    public AudioSource narutoTheme;
    public AudioSource penguinScreamingSound;
    public AudioSource penguinAttackSound;
    public AudioSource penguinFootsteps;
    public VolumeTrigger safeZone;
    public Ray ray;

    //3D & ANIMATION REF /////////////////////////////
    private float model_ref_size = 0.64f;
    private float animation_ref_walk_speed = 0.64f;
    private float animation_ref_run_speed = 1.4f;
    private float slide_time_delay = 0.3f;
    private float jump_time_delay = 0.2f;
    private float next_jump_delay = 0.5f;

    //CONFIG /////////////////////////////////////////
    public float size = 0.90f;

    private float scale = 1f;
    private float walkSpeed = 1.0f;
    private float runSpeed = 2f;
    private float slideSpeed = 5f;
    private float turnSpeed = 200f;
    private float jumpVelocity = 3.5f;
    public float pushPower = 2f;

    //LOCAL VAR //////////////////////////////////////
    //move & animation
    private float speed = 0f;
    private float yVelocity;
    private float curentTurnDirection = 0f;
    private bool moving = false;
    private bool walk = false;
    private bool run = false;
    private bool naruto_run = false;
    private bool slide = false;
    private bool startJumping = false;
    private bool falling = false;
    private float slide_time_start = 0.0f;
    private float jump_time_start = 0.0f;
    private float attack_time_start = 0.0f;
    private float last_Jump = 0.0f;
    private int attack_type = 0;
    private bool wasInPause = false;
    private bool playing_narutoTheme = false;
    private Vector3 lastPosition;
    private Vector3 realVelocity;
    private float lastfootstep = 0f;
    //CODE //////////////////////////////////////////


    void Awake(){
        animator = GetComponent<Animator>();
        animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        //rb = GetComponent<Rigidbody>();
        controller = GetComponent<CharacterController>();
        collider2 = GetComponent<SphereCollider>();
    }

    void Start()
    {
        scale = size/model_ref_size;
        animation_ref_walk_speed = animation_ref_walk_speed * scale;
        animation_ref_run_speed = animation_ref_run_speed * scale;
        walkSpeed = walkSpeed*scale;
        runSpeed = runSpeed*scale;
        slideSpeed = slideSpeed*scale;
        transform.localScale = new Vector3(scale, scale, scale);
        jumpVelocity=jumpVelocity*scale;
        
    }

    void Update()
    {   
        bool stop = gameManager.pause || gameManager.loose;
        if(stop){
            animator.speed = 0f;
            narutoTheme.Stop();
            wasInPause = true;
            return;
        }
        else{
            if(wasInPause){
                wasInPause = false;
                animator.speed = 1f;
            }
        }

        rayManager();

        gravity();

        realSpeed();

        control();

        movePlayer();

        animation_control();

        sound_control();
    }

    /*
    Contrôle du jeu (hors caméra et déplacement ZQSD)
    */
    public void control(){
        
        run = true;
        walk = false;
        speed = runSpeed;

        if(Input.GetKeyDown(KeyCode.N)){
            naruto_run = !naruto_run;
        }

        if(Input.GetKeyDown(KeyCode.Space)){
            jump();
        }

        //UnityEngine.Debug.Log("nb shift :"+nb_shift_press);

        

        //gestion des vitesses :
        if(moving){
            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKeyUp(KeyCode.RightShift)){ //nombre de fois où on appuie sur shift rapidement
                startSlide();
                speed = getSpeedForSlide();
                run = false;
            }
            else{
                slide = false;
            }

            if(Input.GetKey(KeyCode.LeftControl)){
                run=false;
                walk = true;
                speed = walkSpeed;
            }
        }
        else{
            run = false;
            walk = false;
        }

        //gestion du saut
        if(falling){
            jumping();
        }

        //action :
        if (Input.GetMouseButtonDown(0)){
            attack(1);
        }

        if (Input.GetMouseButtonDown(1)){
            attack(2);
        }


    }

    /*
    Déplace le Penguin à la vitesse "speed"
    Control de la direction "par vecteur" :
    Le player "suis" une direction (mouvement plus naturel)
    ZQSD/WASD pour se déplacer dans toutes les directions par rapport à la caméra
    Combinaison possible (Z+Q = avant gauche), les touches peuvent s'annuler (Z+S = avant + arrière = 0)
    Souris pour bouger la caméra (voir ViewController.cs)
    */
    public void movePlayer(){
        curentTurnDirection=0;
        moving = false;
        if(Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.S)
        || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.RightArrow)
        ){
            Vector3 direction = Vector3.zero;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)){ //W = Z en AZERY
                direction += cameraTransform.forward;
            }
            if(Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)){ //A = Q en AZERY
                direction += -cameraTransform.right;
            }
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)){
                direction += -cameraTransform.forward;
            }
            if(Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)){
                direction += cameraTransform.right;
            }

            direction.y = 0f;
            direction.Normalize();

            if(direction.sqrMagnitude > 0.0001f){
            
                Vector3 charForward = transform.forward;
            
                float angle = Vector3.SignedAngle(charForward, direction, Vector3.up);

                if (Mathf.Abs(angle) > 0.1f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.RotateTowards(
                        transform.rotation,
                        targetRot,
                        turnSpeed * Time.deltaTime
                    );
                    curentTurnDirection = transform.InverseTransformDirection(direction).x;
                    
                }

                //Vector3 v = rb.velocity; //version rigid body
                //v.x = transform.forward.x * speed;
                //v.z = transform.forward.z * speed;
                //rb.velocity = v;
                Vector3 move = transform.forward * speed; //version avec CharacterController
                controller.Move(move * Time.deltaTime);

                moving = true;
            }
        } 
    }

    public void rayManager(){
        Vector3 origin;
        Vector3 range = transform.forward;
        if (slide){
            origin = transform.position +  Vector3.up*size*0.2f;
            range = range.normalized * (size+0.25f);
        }
        else{
            origin = transform.position + Vector3.up*size*0.95f;
            range = range.normalized * 0.5f;
        }
        
        Debug.DrawRay(origin, range, Color.red);
        ray = new Ray(origin,range);
    }

    public void animation_control(){
        Vector3 real_speed_vector = realVelocity; //rb.velocity;
        real_speed_vector.y = 0f;
        float real_speed = real_speed_vector.magnitude;

        animator.SetFloat("walkingCoef",real_speed/animation_ref_walk_speed);
        animator.SetFloat("runningCoef",real_speed/animation_ref_run_speed);

        animator.SetBool("walk",walk || (real_speed>0.01f && !falling));
        animator.SetBool("run",(run && moving) || (real_speed>runSpeed && !falling));
        animator.SetBool("naruto_run",run&&naruto_run&&moving);
        animator.SetBool("Slide",slide&& moving);

        slidePitch();

        if(walk || real_speed>0.01f || moving){
            animator.SetTrigger("stop_random_action");
        }

        if(slide){
            controller.height = 0.2f;
            controller.center = new Vector3(0, 0.2f/2f, 0);
            collider2.center = new Vector3(model_ref_size, 0.1f, 0);
        }
        else{
            controller.height = model_ref_size;
            controller.center = new Vector3(0, model_ref_size/2f, 0);
            collider2.center = new Vector3(0, 0.1f, 0);
        }

        animator.SetBool("Falling",falling);

    }

    public void slidePitch(){
        
        float maxPitchAngle = 0f;
        if(moving && slide) maxPitchAngle = 45f;
        float coef = curentTurnDirection;
        if(coef<0) coef=-coef;
        float pitchAngle = maxPitchAngle*coef;
        float pitchSpeed = 100f;
        pitchSpeed = pitchSpeed * Time.deltaTime;

        Vector3 euler = transform.eulerAngles;
        euler.x = 0.0f;
        float eulerZ = euler.z;
        if(eulerZ>180f) eulerZ-=360f; //convert 0;360 to -180;180
        if (curentTurnDirection > 0.0f){ // right
            if(eulerZ > -pitchAngle) eulerZ -= pitchSpeed;
        }
        else if(curentTurnDirection < -0.0f){ // left
            if(eulerZ < pitchAngle) eulerZ += pitchSpeed;
        }
        else{
            if(eulerZ>0) eulerZ-=pitchSpeed;
            else if(eulerZ<0) eulerZ+=pitchSpeed;
        }
        if (eulerZ < 0){
            eulerZ += 360f;
        }
        euler.z = eulerZ;
        transform.rotation = Quaternion.Euler(euler);
    }

    public void sound_control(){
        if(run && naruto_run && moving){
            if(!playing_narutoTheme){
                narutoTheme.Play();
                playing_narutoTheme = true;
            }
        }
        else{
            narutoTheme.Stop();
            playing_narutoTheme = false;
        }
        footsteps();
        
    }

    public void footsteps(){
        if((walk || run) && moving && controller.isGrounded){
            if(Time.time-lastfootstep >= 0.625/2/speed){
                penguinFootsteps.Play();
                lastfootstep = Time.time;
            }
        }
    }

    public void startSlide(){
        if(!slide){
            slide_time_start=Time.time;
        }
        slide=true;
    }
    public float getSpeedForSlide(){
        if (Time.time - slide_time_start > slide_time_delay){
            return slideSpeed;
        }
        else{
            return 0f;
        }
    }

    public void jump(){
        if(controller.isGrounded && !falling && Time.time-last_Jump > next_jump_delay){
             GameManager.OnGlobalMessage?.Invoke(GameManager.GlobalMessage.Jump);
            startJumping = true;
            falling = true;
            jump_time_start = Time.time;
            animator.SetTrigger("Jump");
        }
    }

    public void jumping(){
        if (startJumping){
            if(Time.time-jump_time_start>=jump_time_delay || (run && naruto_run)){

                //Vector3 v = rb.velocity; //version rigid body
                //v.y = 0f;
                //rb.velocity = v;
                //rb.velocity += Vector3.up * jumpVelocity;
                startJumping = false;

                yVelocity = jumpVelocity; //version avec CharacterController

            }
        }
        else{
            if (controller.isGrounded){
                if(yVelocity <= 0.0f){ //si descend
                    falling = false;
                    last_Jump = Time.time;
                }
                else{
                    walk = false;
                }
            }
            else{
                walk = false;
            }
        }
    } 

    public void attack(int type){

        attack_time_start = Time.time;
        attack_type = type;
        if(type == 1){
            animator.SetTrigger("Attack");
            penguinAttackSound.Play();
            if(slide){
                GameManager.OnGlobalMessage?.Invoke(GameManager.GlobalMessage.SlideAttack);
            }
            else GameManager.OnGlobalMessage?.Invoke(GameManager.GlobalMessage.Attack);
        }
        else if(type == 2){
            animator.SetTrigger("Screaming");
            penguinScreamingSound.Play();
            GameManager.OnGlobalMessage?.Invoke(GameManager.GlobalMessage.Screaming);
        }

    }


    public void gravity(){
        if (controller.isGrounded && yVelocity < 0)
        yVelocity = -2f;

        yVelocity += -9.81f * Time.deltaTime;

        Vector3 move = new Vector3(0, yVelocity, 0);
        controller.Move(move * Time.deltaTime);
    }


    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody rb = hit.collider.attachedRigidbody;

        if (rb == null || rb.isKinematic)
            return;

        if (hit.moveDirection.y < -0.3f)
            return;

        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);

        rb.AddForce(pushDir * pushPower, ForceMode.Impulse);
    }


    public void realSpeed(){
        realVelocity = (transform.position - lastPosition) / Time.deltaTime;
        lastPosition = transform.position;
    }

    public float getSlideSpeed(){
        return slideSpeed;
    }

    public bool inSafeZone(){
        return safeZone.playerInside;
    }
            
}

