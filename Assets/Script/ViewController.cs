using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ViewController : MonoBehaviour
{
    public Penguin target;

    public GameManager gameManager;

    public Vector3 offset;

    public Transform view_camera;
    
    public float mouseSensitivity = 2f;

    public float cameraDefaultAngle = 5f;
    public float minX = -80f;
    public float maxX = 80f;

    public float autoRotateSpeed = 300f;

    public float cameraDefaultDistance = 2f;
    public float zoomSpeed = 0.125f;
    private float zoom = 1f;
    private float maxZoom = 3.0f;
    private float minZoom = 0.66f;

    private float lastActivity = 0f;
    public float timeBeforeFollow = 1f;

    private float mouseX = 0f;
    private float mouseY = 0f;
    public Transform cameraY;

    private float xRotation = 0f;

    public LayerMask collisionMask;
    public float cameraRadius = 0.3f;

    


    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {   
        bool stop = gameManager.pause || gameManager.loose;
        if(stop) return;

        zoomControl();

        transform.position = target.transform.position + new Vector3(0f,target.size,0f);
        float oldX = mouseX;
        float oldY = mouseY;
        mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        if(oldX!=mouseX || oldY!=mouseY){
            lastActivity = Time.time;
        }

        transform.Rotate(Vector3.up * mouseX);

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minX, maxX);
        cameraY.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        followTarget();
    }

    void followTarget(){
        if(Time.time-lastActivity>timeBeforeFollow){
            followVector(transform,target.transform.forward,Vector3.up);
            FollowVectorY(cameraY,cameraDefaultAngle);
        }
    }

    void followVector(Transform t, Vector3 target, Vector3 axis){
        float angle = Vector3.SignedAngle(t.forward, target, axis);
        float coef = Mathf.Abs(angle/180);
        if (Mathf.Abs(angle) > 0.1f){
            Quaternion targetRot = Quaternion.LookRotation(target);
            t.rotation = Quaternion.RotateTowards(
                t.rotation,
                targetRot,
                autoRotateSpeed * coef * Time.deltaTime 
            );
        }
    }

    void FollowVectorY(Transform t, float target){
        float angle = target - xRotation;
        float coef = angle / 180f;

        xRotation += autoRotateSpeed * coef * Time.deltaTime;
        xRotation = Mathf.Clamp(xRotation, minX, maxX);

        t.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    void zoomControl(){
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        zoom -= scroll*zoomSpeed;
        if(zoom*cameraDefaultDistance>maxZoom){
            zoom = maxZoom/cameraDefaultDistance;
        }
        else if(zoom*cameraDefaultDistance<minZoom){
            zoom = minZoom/cameraDefaultDistance;
        }

        float wantedDistance = cameraDefaultDistance*zoom;
        float finalDistance = wantedDistance;

        //vecteur caméra/joueur
        Vector3 desiredCameraPos = cameraY.position + cameraY.TransformDirection(new Vector3(0, 0, -wantedDistance));
        Vector3 dir = (desiredCameraPos - cameraY.position).normalized;
        RaycastHit hit;

        //détecte une colision entre le joueur et la caméra
        if (Physics.SphereCast(
            cameraY.position,
            cameraRadius,
            dir,
            out hit,
            wantedDistance,
            collisionMask))
        {
            finalDistance = hit.distance;
        }


        view_camera.localPosition = new Vector3(0,0,-finalDistance);
    }

}
