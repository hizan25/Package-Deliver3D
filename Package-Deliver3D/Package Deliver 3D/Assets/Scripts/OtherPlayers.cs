using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OtherPlayers : MonoBehaviour
{
    public GameObject SFX;
    public GameObject GUN, idleguntrans, shootingguntrans;
    public GameObject Bullettrans, bullet;
    public float Timer;
    public bool onshooting = false;
    // Start is called before the first frame update
    void Start()
    {

    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Car") || other.CompareTag("EnemyBullet"))
        {
            if (other.CompareTag("EnemyBullet"))
            {
                Destroy(other.gameObject);
                GameObject moneyStack1 = Instantiate(SFX, Bullettrans.transform.position, Quaternion.identity);
                Destroy(moneyStack1, 0.5f);
            }
            GameObject moneyStack = Instantiate(SFX, Bullettrans.transform.position, Quaternion.identity);
            Destroy(moneyStack, 0.5f);
            Vehicle.instance.oncarhit(true,this.gameObject);
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (onshooting) 
        { 
        Timer -= Time.deltaTime;
        if (Timer <= 0f)
        {
            GameObject ball = Instantiate(bullet, Bullettrans.transform.position, Bullettrans.transform.rotation);
            Destroy(ball, 3f);
            Timer = 2.5f;
        }
    }
    }
}
