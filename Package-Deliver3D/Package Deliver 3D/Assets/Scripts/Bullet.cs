using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject SFX;
    public bool boss;
    public int destrint;
    void Start()
    {
        Invoke("destroyit", destrint);
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ENV"))
        {
            GameObject moneyStack = Instantiate(SFX, this.gameObject.transform.position, Quaternion.identity);
            Destroy(moneyStack, 0.5f);
            Destroy(this.gameObject);
        }
    }

        void destroyit()
    {
        GameObject moneyStack = Instantiate(SFX, this.gameObject.transform.position, Quaternion.identity);
        Destroy(moneyStack, 0.5f);
        //if(!boss)
        Destroy(this.gameObject);
    }
    // Update is called once per frame
    void Update()
    {
      //  this.GetComponent<Rigidbody>().AddRelativeForce(new Vector3(0, launchVelocity, 0));
        this.GetComponent<Rigidbody>().velocity = transform.TransformDirection(Vector3.forward * 10);
    }
}
