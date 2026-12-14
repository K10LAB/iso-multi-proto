using System;
//using System.Numerics;
using Unity.Mathematics;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
public class cameraController : NetworkBehaviour
{
    [SerializeField] private Camera camMain;
    [SerializeField] private Camera camTele;

    
    [SerializeField] public Quaternion camRot;
    
    [SerializeField] private float maxFollowDistance;

    [SerializeField] private float mouseZoom = 1f;
    
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(!IsOwner)return;
        
        
        camMain.gameObject.SetActive(true);
        
            //camRot = Quaternion.Euler(rotationOfPos, 45, 0);
            //currentcamRot = Quaternion.Euler(rotationOfPos, 45, 0);
        GameObject gC = GameObject.Find("Game Canvas");
        gC.GetComponent<Canvas>().worldCamera  = camMain.GetComponent<Camera>();;
            
        
        
        
    }
    

    // Update is called once per frame
    void Update()
    {
        if(!IsOwner)return;
        
        //scamController();
        //camRotation();
    }
    /*
    void camRotation()
    {
        camRot = Quaternion.Lerp(camRot, currentcamRot, camtransitionTime * Time.deltaTime);
       
        camMain.transform.position = posAfterMouse + camRot * (mouseZoom * distanceFromPL * Vector3.up);
        camMain.transform.LookAt(posAfterMouse);
    }
    */

    void camController()
    {
        //if(Keyboard.current.qKey.wasPressedThisFrame) currentcamRot = Quaternion.Euler(currentcamRot.eulerAngles.x, currentcamRot.eulerAngles.y+90, 0);
        //if(Keyboard.current.eKey.wasPressedThisFrame) currentcamRot = Quaternion.Euler(currentcamRot.eulerAngles.x, currentcamRot.eulerAngles.y-90, 0);

        mouseZoom += Mouse.current.scroll.ReadValue().y/10f;
        mouseZoom = Mathf.Clamp(mouseZoom, 0f, 1f);

        Vector2 mousePos = Mouse.current.position.ReadValue();
        float xN = mousePos.x/Screen.width*2-1f;
        float yN = mousePos.y/Screen.height*2-1f;

        camMain.transform.position =  transform.position + camRot * new Vector3(-xN * maxFollowDistance, 0 ,-yN * maxFollowDistance);


    }
}
