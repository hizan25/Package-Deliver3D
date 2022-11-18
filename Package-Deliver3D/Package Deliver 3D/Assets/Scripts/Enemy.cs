using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    public Vector3 desiredDirection;
    public GameObject currentenemy;
    public float mistakeRadius = 1f;
    public GameObject SFX,SFXBOSS;
    private float Timer;
    public GameObject Bullettrans, bullet;
    public GameObject GUN, idleguntrans, shootingguntrans;
    public GameObject main;
    public Transform boxPlacement;
    private int lasttoaimat;
    public Animator anim;
    public bool BOSS;
    public Slider bossSlider;
    public float shootevery;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            if (BOSS)
            {
                if (bossSlider.value <= 0)
                {
                    GameObject moneyStack = Instantiate(SFXBOSS, other.gameObject.transform.position, Quaternion.identity);
                    Destroy(this.gameObject);
                    Destroy(moneyStack, 0.5f);
                    Destroy(other.gameObject);
                }
                else
                {
                    bossSlider.value -= 0.1f;
                    GameObject moneyStack = Instantiate(SFX, other.gameObject.transform.position, Quaternion.identity);
                   // Destroy(this.gameObject);
                    Destroy(moneyStack, 0.5f);
                    Destroy(other.gameObject);
                }
                

            }
            else 
            {
            GameObject moneyStack = Instantiate(SFX, this.gameObject.transform.position, Quaternion.identity);
            Destroy(this.gameObject);
            Destroy(moneyStack, 0.5f);
            Destroy(other.gameObject);
            }

        }

    }
            // Update is called once per frame
            void FixedUpdate()
    {
        desiredDirection = (transform.position - currentenemy.transform.position) + Random.onUnitSphere * mistakeRadius;

        if (desiredDirection.z < 10 && desiredDirection.z > -4)
        {

            if (main.gameObject.activeInHierarchy)
            {
                Vector3 targetpos = new Vector3(main.gameObject.transform.position.x, this.transform.position.y, main.gameObject.transform.position.z);
                this.transform.LookAt(targetpos);

                Vector3 targetpostrans1 = new Vector3(main.gameObject.transform.position.x, main.gameObject.transform.position.y + 0.7f, main.gameObject.transform.position.z);
                Bullettrans.transform.LookAt(targetpostrans1);

                GUN.transform.position = shootingguntrans.transform.position;
                GUN.transform.rotation = shootingguntrans.transform.rotation;
                anim.SetBool("shoot idle", true);

                Timer -= Time.deltaTime;
                if (Timer <= 0f)
                {
                    GameObject ball = Instantiate(bullet, Bullettrans.transform.position, Bullettrans.transform.rotation);
                    Destroy(ball, 3f);
                    Timer = shootevery;
                }
            }
            else if(boxPlacement.gameObject.transform.childCount > 0)
            {

                
                if (boxPlacement.gameObject.transform.GetChild(lasttoaimat) != null) 
                { 
                Vector3 targetpos = new Vector3(boxPlacement.gameObject.transform.GetChild(lasttoaimat).position.x, this.transform.position.y, boxPlacement.gameObject.transform.GetChild(lasttoaimat).position.z);
                this.transform.LookAt(targetpos);


                    Vector3 targetpostrans1 = new Vector3(boxPlacement.gameObject.transform.GetChild(lasttoaimat).position.x, boxPlacement.gameObject.transform.GetChild(lasttoaimat).position.y + 0.7f, boxPlacement.gameObject.transform.GetChild(lasttoaimat).position.z);
                    Bullettrans.transform.LookAt(targetpostrans1);

                    GUN.transform.position = shootingguntrans.transform.position;
                    GUN.transform.rotation = shootingguntrans.transform.rotation;
                    anim.SetBool("shoot idle", true);
              
                }
                else
                {
                    int x = Random.Range(0, boxPlacement.gameObject.transform.childCount);
                    lasttoaimat = x;
                }

                Timer -= Time.deltaTime;
                if (Timer <= 0f)
                {
                    GameObject ball = Instantiate(bullet, Bullettrans.transform.position, Bullettrans.transform.rotation);
                    Destroy(ball, 3f);
                    Timer = shootevery;
                }
            }


            else
            {
                anim.SetBool("shoot idle", false);
                anim.SetBool("idle", true);
                GUN.transform.position = idleguntrans.transform.position;
                GUN.transform.rotation = idleguntrans.transform.rotation;
            }
           
        }
    }
}
