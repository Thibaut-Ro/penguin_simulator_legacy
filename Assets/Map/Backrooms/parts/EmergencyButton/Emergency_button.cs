using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Emergency_button : MonoBehaviour{   

    public GameManager gameManager;
    public Penguin player;
    private bool activatedButton = false;
    private AudioSource soundEffect;

    public Transform button;
    
    void Awake(){

        soundEffect = GetComponent<AudioSource>(); 
    }

    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    void activButton(){
        if(!activatedButton){
            activatedButton = true;
            soundEffect.Play();
            gameManager.activeButton();
            Vector3 pos = button.position;
            pos.y -= 0.07f;
            button.position = pos;
        }

    }

     void eventManager(GameManager.GlobalMessage action){
        float distance = Vector3.Distance(transform.position,player.transform.position);
        if (action == GameManager.GlobalMessage.Attack && distance<1.5f){
            activButton();
        }
    }

    void OnEnable(){
        GameManager.OnGlobalMessage += eventManager;
    }

    void OnDisable(){
        GameManager.OnGlobalMessage -= eventManager;
    }
}
