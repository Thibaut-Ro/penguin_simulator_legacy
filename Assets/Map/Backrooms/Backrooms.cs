using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class Backroom : MonoBehaviour
{

    public VolumeTrigger outsideDetector;
    public VolumeTrigger insideDetector;

    public GameObject room;

    public GameObject decor;

    public AmongUsBackroom amongUs;

    private bool isInside;

    private AudioSource soundEffect;
    private bool isInsideTrigger;

    // Start is called before the first frame update
    void Start(){
        soundEffect = GetComponent<AudioSource>(); 
    }

    // Update is called once per frame
    void Update()
    {
        active();
    }


    void active(){
        bool outD = outsideDetector.playerInside;
        bool inD = insideDetector.playerInside;

        if(outD){
            if (inD){
                if (!isInside)
                {
                    isInsideTrigger = true;
                }
            }
            isInside = inD;
        }

        if(isInsideTrigger){
            if(amongUs.isActive()){
                soundEffect.Play();
            }
            isInsideTrigger = false;
        }


        activeChildren(outD||isInside);
    }
    

    void activeChildren(bool active){
        //backroom :
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(active);
        }
        if(amongUs.isActive()){
            amongUs.gameObject.SetActive(active);
        }
        //monde par défaut :
        foreach (Transform child in decor.transform)
        {
            child.gameObject.SetActive(!active);
        }
        room.SetActive(!active); //salle Guernesey
        
    }
}