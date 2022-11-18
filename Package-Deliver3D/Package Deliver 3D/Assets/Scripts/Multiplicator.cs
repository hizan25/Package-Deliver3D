using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Multiplicator : MonoBehaviour
{
    // Start is called before the first frame update
    public int n;
    public static Multiplicator instance;
    private void Awake()
    {
        if (!instance)
        {
            instance = this;
        }
    }
    void Start()
    {
        //transform.GetChild(1).GetComponent<TextMeshPro>().text = "" + n;
    }

    // Update is called once per frame
    void Update()
    {
        //if(//!isMulti)
        {
            //startCount = GameManager.instance.count;
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        
    }
}
