using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Dreamteck.Splines;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class Vehicle : MonoBehaviour
{
    // Start is called before the first frame update
    public List<GameObject> boxList = new List<GameObject>();
    public Transform boxPlacement;
    public Transform stockPlacement;
    public Transform cameraPlacement;
    private Vector3 hitPos;
    private Vector3 camPos;
    public GameObject[] moneyPoint;
    public Animator anim;
    public bool isOnce;
    public bool isHit;
    public Transform[] PlayersPos;
    public bool isStep;
    public GameObject MainChar;
    public float k;
    public int n,enemynumber;
    public List<Rigidbody> ragDoll = new List<Rigidbody>();
    public GameObject SFX;
    public static Vehicle instance;
    private bool lose = false;
    public float mistakeRadius = 1f;
    public Vector3 desiredDirection;
    public GameObject currentenemy;
    public GameObject[] allenemies;
    public bool startshooting = false;
    public Transform startrotation;
    public GameObject GUN,idleguntrans,shootingguntrans;
    public OtherPlayers[] otherplayers;
    public SplineFollower splinespeed, splinespeedcam;
    private float Timer;
    public GameObject Bullettrans,bullet;
    public BoxCollider mainbox;
    private int lasttoaimat, startcount;
    [Range(0f, 1f)] [SerializeField] private float DistanceFactor, Radius;


    void Awake()
    {
        if (!instance)
            instance = this;

        if(GameManager.instance != null)
        GameManager.instance.anim = anim;

    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isStep)
        {
            stockPlacement.transform.Translate(0, 0, -3.8f * Time.deltaTime);
            CamFollower.instance.gameObject.SetActive(true);
            if (stockPlacement.childCount == 0)
            {
                Debug.Log("end point");
                InGameUI.instance.Invoke("particleComplete", 1f);
                InGameUI.instance.Invoke("LevelCompleted", 2f);
                isStep = false;
            }
            if (stockPlacement.transform.childCount == 1)
            {
                stockPlacement.transform.GetChild(0).parent = null;
                Debug.Log("Step hit");
            }
        }
        if (Input.GetMouseButtonDown(1))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
    private void FixedUpdate()
    {
        //check enemy where and start shooting
         desiredDirection = (currentenemy.transform.position - transform.position) + Random.onUnitSphere * mistakeRadius;

        if(desiredDirection.z < 10 && desiredDirection.z>-4 && currentenemy.gameObject.transform.childCount > 0)
        {

            //main player shooting
          
           
                GameManager.instance.isShooting = true;
                Vector3 targetpos = new Vector3(currentenemy.gameObject.transform.GetChild(0).transform.position.x, MainChar.transform.position.y, currentenemy.gameObject.transform.GetChild(0).transform.position.z);
                MainChar.transform.LookAt(targetpos);
                GUN.transform.position = shootingguntrans.transform.position;
                GUN.transform.rotation = shootingguntrans.transform.rotation;
                splinespeed.followSpeed = 2;
                splinespeedcam.followSpeed = 2;


                Timer -= Time.deltaTime;
                if (Timer <= 0f && MainChar.gameObject.activeInHierarchy)
                {

                Vector3 targetpostrans = new Vector3(currentenemy.gameObject.transform.GetChild(0).transform.position.x, currentenemy.gameObject.transform.GetChild(0).transform.position.y + 0.7f, currentenemy.gameObject.transform.GetChild(0).transform.position.z);
                Bullettrans.transform.LookAt(targetpostrans);
                //Bullettrans.transform.rotation *= Quaternion.FromToRotation(Vector3.left, Vector3.forward);


                GameObject ball = Instantiate(bullet, Bullettrans.transform.position, Bullettrans.transform.rotation);
                    Destroy(ball, 3f);
                    Timer = 2f;
                }


            //other player shooting
            for (int i = 0; i < GameManager.instance.otherplayers.Length; i++)
            {
                if (currentenemy.gameObject.transform.childCount > 0)
                {
                    

                    startshooting = true;
                    if (otherplayers[i] != null)
                    {

                        //int x = Random.Range(0, currentenemy.gameObject.transform.childCount);
                        //lasttoaimat = x;

                        if (i < currentenemy.gameObject.transform.childCount)
                        {
                            

                           // if (startcount > currentenemy.gameObject.transform.childCount-1)
                                //startcount = 0;

                        Vector3 targetpos1 = new Vector3(currentenemy.gameObject.transform.GetChild(i).transform.position.x, otherplayers[i].transform.position.y, currentenemy.gameObject.transform.GetChild(i).transform.position.z);

                        OtherPlayers oth = boxPlacement.GetChild(i).GetComponent<OtherPlayers>();
                        oth.transform.transform.LookAt(targetpos1);

                         Vector3 targetpostrans1 = new Vector3(currentenemy.gameObject.transform.GetChild(i).transform.position.x, 
                         currentenemy.gameObject.transform.GetChild(i).transform.position.y + 0.7f, currentenemy.gameObject.transform.GetChild(i).transform.position.z);
                        oth.Bullettrans.transform.LookAt(targetpostrans1);
                            //otherplayers[i].Bullettrans.transform.rotation *= Quaternion.FromToRotation(Vector3.left, Vector3.forward);


                        oth.GUN.transform.position = otherplayers[i].shootingguntrans.transform.position;
                        oth.GUN.transform.rotation = otherplayers[i].shootingguntrans.transform.rotation;
                        oth.onshooting = true;
                        
                        }
                      
                    }

                }
            }

        }


        else if (startshooting && desiredDirection.z<-5 || currentenemy.gameObject.transform.childCount==0)
        {

            //other and main player stops shooting
            GameManager.instance.isShooting = false;

            splinespeed.followSpeed = 10;
            splinespeedcam.followSpeed = 10;
            // Quaternion target = Quaternion.Euler(new Vector3(0, -45, 0));

            for (int i = 0; i < GameManager.instance.otherplayers.Length; i++)
            {
                if (otherplayers[i] != null)
                {
                    otherplayers[i].transform.rotation = startrotation.rotation;
                    otherplayers[i].GUN.transform.position = otherplayers[i].idleguntrans.transform.position;
                    otherplayers[i].GUN.transform.rotation = otherplayers[i].idleguntrans.transform.rotation;
                    otherplayers[i].onshooting = false;

                }

            }
            MainChar.transform.rotation = startrotation.rotation;
            GUN.transform.position = idleguntrans.transform.position;
            GUN.transform.rotation = idleguntrans.transform.rotation;
            enemynumber++;


            if(enemynumber<= allenemies.Length-1)
            currentenemy = allenemies[enemynumber];


            startshooting = false;

        }




        //check if u lose
        if (boxPlacement.childCount == 0 && MainChar.gameObject.activeInHierarchy == false && !lose)
        {

            GameManager.instance.GetComponent<GameManager>().enabled = false;
            InGameUI.instance.Invoke("LevelFailed", 1.6f);
            GameManager.instance.isVehicleHitCar = true;
            GameManager.instance.isOnce = false;
            GameManager.instance.isStart = true;
            GameManager.instance.n = 0;
            if (SoundManager.instance)
                SoundManager.instance.playMySound(SoundManager.instance.vehicleTouch);

            lose = true;
        }



        ChangeFormat();
    }
    public void oncarhit(bool other,GameObject obj)
    {
       


        if (!other)
        {
            GameObject moneyStack = Instantiate(SFX, this.gameObject.transform.position, Quaternion.identity);
            Destroy(moneyStack, 0.5f);
            MainChar.gameObject.SetActive(false);
           // mainbox.enabled = false;
        }
        else
        {
            Destroy(obj);
        }
       

       
    }
    void ChangeFormat()
    {
        if (boxPlacement.childCount > 0) 
        { 

        for (int i = 0; i < boxPlacement.childCount; i++)
        {
            var x = DistanceFactor * Mathf.Sqrt(i) * Mathf.Cos(i * Radius);
            var z = DistanceFactor * Mathf.Sqrt(i) * Mathf.Sin(i * Radius);

            var NewPos = new Vector3(x, -0.30f, z);

            boxPlacement.transform.GetChild(i).DOLocalMove(NewPos, 0.5f).SetEase(Ease.OutBack);
        }

        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Box"))
        {

            GameManager.instance.otherplayers[n] = other.gameObject.transform.GetChild(0).gameObject.GetComponent<Animator>();
            otherplayers[n] = other.gameObject.transform.gameObject.GetComponent<OtherPlayers>();


            other.gameObject.tag = "Obstacle";
            boxList.Add(other.gameObject);

            other.transform.parent = boxPlacement;
            ChangeFormat();

            // other.transform.position = PlayersPos[n].transform.position;
            n++;
            GameManager.instance.hitPos = GameManager.instance.vehicleParent.position;
            GameManager.instance.camPos = GameManager.instance.cameraParent.position;
            if (SoundManager.instance)
                SoundManager.instance.playMySound((SoundManager.instance.boxTouch));
        }
        if(other.CompareTag("CheckPoint")&&!isOnce)
        {
            Debug.Log("Checkpoint entered");
            int m = boxPlacement.childCount;
            int l = stockPlacement.childCount+m;
            if (m!=0)
            {
                for (int i = 0; i < m; i++)
                {
                    GameObject moneyStack = Instantiate(moneyPoint[Random.Range(0, moneyPoint.Length)], boxPlacement.GetChild(i).position, Quaternion.identity);
                    moneyStack.transform.parent = stockPlacement;
                    moneyStack.transform.rotation = Quaternion.Euler(0,90,0);
                    k += 0.5f;
                    boxPlacement.GetChild(i).gameObject.SetActive(false);
                    boxList.Remove(boxPlacement.GetChild(i).gameObject);
                    Destroy(boxPlacement.GetChild(i).gameObject, 0.5f);
                    isOnce = true;
                }
                other.transform.GetChild(0).gameObject.SetActive(true);
                other.transform.GetChild(1).gameObject.SetActive(false);
                other.transform.GetChild(2).gameObject.SetActive(false);
                InGameUI.instance.Invoke("MoneyParticle", 0.1f);
                if (SoundManager.instance)
                    SoundManager.instance.playMySound((SoundManager.instance.cashRegister));
            }
        }
        if (other.CompareTag("Car") || other.CompareTag("EnemyBullet"))
        {
            if (other.CompareTag("EnemyBullet") && MainChar.gameObject.activeInHierarchy)
             {
                Destroy(other.gameObject);
                GameObject moneyStack = Instantiate(SFX, Bullettrans.transform.position, Quaternion.identity);
                Destroy(moneyStack, 0.5f);
            }
            if(MainChar.gameObject.activeInHierarchy)
            oncarhit(false,null);

            /*Invoke("CheckingCarHit", 0.1f);
            if (stockPlacement.childCount == 0 && boxPlacement.childCount == 0 && GameManager.instance.n!=0)
            {
                GameManager.instance.GetComponent<GameManager>().enabled = false;
                InGameUI.instance.Invoke("LevelFailed", 1.6f);
                Debug.Log("Level failed");
            }
            GameManager.instance.isVehicleHitCar = true;
            GameManager.instance.isOnce = false;
            GameManager.instance.isStart=true;
            GameManager.instance.n = 0;
            GetComponent<BoxCollider>().isTrigger = false;
            GetComponent<Rigidbody>().isKinematic = false;
            gameObject.GetComponent<Rigidbody>().constraints= RigidbodyConstraints.None;
            Debug.Log("car inner hit");
            GetComponent<Vehicle>().enabled = false;
            Destroy(gameObject, 2f);
            if (SoundManager.instance)
                SoundManager.instance.playMySound((SoundManager.instance.vehicleTouch));*/
        }
        if (other.CompareTag("Step"))
        {
            isStep = true;
            boxPlacement.transform.parent = null;
            stockPlacement.transform.parent = null;
        }
        if (other.CompareTag("Ground"))
        {
            //Debug.Log("Step hit");
            //InGameUI.instance.Invoke("MoneyParticle", 0.1f);
            CamFollower.instance.GetComponent<CamFollower>().enabled = true;
        }
    }
    public void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("CheckPoint"))
        {
            isOnce = false;
        }
    }
    public void CheckingCarHit()
    {
        if (boxPlacement.childCount != 0)
        {
            for (int i = 0; i < boxList.Count; i++)
            {
                boxList[i].gameObject.GetComponent<Rigidbody>().isKinematic = false;
                boxList[i].transform.parent = null;
                boxList[i].gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
                Destroy(boxList[i], 2f);
                Debug.Log("car inner hit");
            }
        }

        if (stockPlacement.childCount != 0)
        {
            for (int i = 0; i < stockPlacement.childCount; i++)
            {
                stockPlacement.GetChild(i).transform.parent = GameManager.instance.transform;
                stockPlacement.GetChild(i).GetComponent<BoxCollider>().isTrigger = false;
                stockPlacement.GetChild(i).GetComponent<Rigidbody>().isKinematic = false;
                Destroy(GameManager.instance.transform.GetChild(i).gameObject, 0.1f);
                Debug.Log("stock currency point");
                isHit = true;
            }
        }
    }
}
//IEnumerator ClonePop()
//{
//    yield return new WaitForSeconds(0.001f);
//}
//StartCoroutine("ClonePop");
