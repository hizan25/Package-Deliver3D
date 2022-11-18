using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stock : MonoBehaviour
{
    // Start is called before the first frame update
    public MeshRenderer stack;
    void Start()
    {
        stack = GetComponent<MeshRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Step"))
        {
            Debug.Log("stock entered step");
            Vehicle.instance.stockPlacement.position += new Vector3(0, 0.15f, 0);
            transform.parent = null;
            transform.position = other.transform.position+new Vector3(0f,1f,0f);
            other.gameObject.SetActive(false);
            InGameUI.instance.Invoke("MoneyParticle", 0.1f);
        }
    }
}
