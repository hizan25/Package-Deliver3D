using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Dreamteck.Splines;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject newVehicle;
    public Transform vehicleParent;
    public Transform cameraParent;
    public Vector3 hitPos;
    public Vector3 camPos;

    public int n;
    public Animator anim;
    public bool isVehicleHitCar;
    public bool isOnce;
    public bool isStart;
    public bool isShooting;
    public Animator[] otherplayers;

    public GameObject enemy;
    public static GameManager instance;
    void Awake()
    {
        if (!instance)
            instance = this;
    }
    void Start()
    {

    }


    
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {

            isShooting = true;
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            
            isShooting = false;
        }

        if (Input.GetMouseButton(0)&&!isStart)
        {
            //player running
            vehicleParent.GetComponent<SplineFollower>().follow = true;
            cameraParent.GetComponent<SplineFollower>().follow = true;
            InGameUI.instance.help.SetActive(false);

            if (!isShooting) 
            {
                //running without shooting
                if (anim != null) { 
                anim.SetBool("run", true);
                anim.SetBool("shoot idle", false);
                anim.SetBool("shoot run", false);
                anim.SetBool("idle", false);
                }


                for (int i =0; i< otherplayers.Length; i++)
                {
                    if (otherplayers[i] != null) 
                    { 
                    otherplayers[i].SetBool("run", true);
                    otherplayers[i].SetBool("shoot idle", false);
                    otherplayers[i].SetBool("shoot run", false);
                    otherplayers[i].SetBool("idle", false);
                    }
                }

            


            }
            else
            {
                //shooting while run
                if (anim != null) { 
                    anim.SetBool("run", false);
                    anim.SetBool("shoot idle", false);
                     anim.SetBool("idle", false);
                     anim.SetBool("shoot run", true);
                }

                for (int i = 0; i < otherplayers.Length; i++)
                {
                    if (otherplayers[i] != null) {
                        otherplayers[i].SetBool("run", false);
                    otherplayers[i].SetBool("shoot idle", false);
                    otherplayers[i].SetBool("idle", false);
                    otherplayers[i].SetBool("shoot run", true);
                    }
                }


            }
        }
        else
        {
            //player not running
            vehicleParent.GetComponent<SplineFollower>().follow = false;
            cameraParent.GetComponent<SplineFollower>().follow = false;

            //player not shooting while idle
            if (!isShooting)
            {
                if (anim != null) { 
                    anim.SetBool("run", false);
                    anim.SetBool("shoot idle", false);
                    anim.SetBool("shoot run", false);
                    anim.SetBool("idle", true);
                }

                for (int i = 0; i < otherplayers.Length; i++)
                {
                    if (otherplayers[i] != null) 
                    {
                        otherplayers[i].SetBool("run", false);
                        otherplayers[i].SetBool("shoot idle", false);
                        otherplayers[i].SetBool("shoot run", false);
                        otherplayers[i].SetBool("idle", true);
                    }
                }
            }
            //player shooting while idle
            else
                {

                if (anim != null) { 
                anim.SetBool("run", false);
                anim.SetBool("shoot idle", true);
                anim.SetBool("shoot run", false);
                anim.SetBool("idle", false);

                }

                for (int i = 0; i < otherplayers.Length; i++)
                {
                    if (otherplayers[i] != null) {
                        otherplayers[i].SetBool("run", false);
                    otherplayers[i].SetBool("shoot idle", true);
                    otherplayers[i].SetBool("shoot run", false);
                    otherplayers[i].SetBool("idle", false);
                    }

                }

            }
        }
        if (isVehicleHitCar)
        {
            StartCoroutine("ClonePop");
            vehicleParent.GetComponent<SplineFollower>().follow = false;
            cameraParent.GetComponent<SplineFollower>().follow = false;
            isVehicleHitCar = false;
        }
    }
    public void VehiHitPos()
    {
        GameObject newDeliveryVehicle = Instantiate(newVehicle);
        newDeliveryVehicle.transform.parent = vehicleParent;
        newDeliveryVehicle.transform.position = hitPos;
        vehicleParent.position = hitPos;
        cameraParent.position = camPos;
        vehicleParent.rotation = Quaternion.Euler(0, 0, 0);
        cameraParent.rotation = Quaternion.Euler(0, 0, 0);
        Debug.Log("hit function");
    }
    IEnumerator ClonePop()
    {
        yield return new WaitForSeconds(2.5f);
        isStart = false;
        if(!isOnce)
        {
            vehicleParent.position = hitPos;
            cameraParent.position = camPos;
            vehicleParent.rotation = Quaternion.Euler(0, 0, 0);
            cameraParent.rotation = Quaternion.Euler(0, 0, 0);
            GameObject newDeliveryVehicle = Instantiate(newVehicle);
            newDeliveryVehicle.transform.parent = vehicleParent;
            newDeliveryVehicle.transform.position = hitPos;
            n++;
            isOnce = true;
        }
        Debug.Log("hit function");
    }
    
}
