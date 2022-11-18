using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    // Start is called before the first frame update
    public List<Rigidbody> ragDoll = new List<Rigidbody>();
    public static Character instance;
    void Awake()
    {
        if (!instance)
            instance = this;

    }

    void Start()
    {
        DeactiveRagDoll();
    }

    // Update is called once per frame
    void Update()
    {
        //ActiveRagDoll();
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Car"))
        {
            Character.instance.Invoke("ActiveRagDoll", 1f);
        }
    }
    public void ActiveRagDoll()
    {
        //for (int i = 0; i < players.Length; i++)
        //{
        //    players[i].anim.enabled = false;
        //    Debug.Log("two collisions");
        //}
        //GetComponent<Collider>().isTrigger = true;
        //GetComponent<Rigidbody>().isKinematic = true;
        for (int i = 0; i < ragDoll.Count; i++)
        {
            ragDoll[i].isKinematic = false;
            ragDoll[i].gameObject.GetComponent<Collider>().isTrigger = false;
        }
        //this.gameObject.position =;
    }
    public void DeactiveRagDoll()
    {
        for (int i = 0; i < ragDoll.Count; i++)
        {
            ragDoll[i].isKinematic = true;
            ragDoll[i].gameObject.GetComponent<Collider>().isTrigger = true;
        }
    }
}
