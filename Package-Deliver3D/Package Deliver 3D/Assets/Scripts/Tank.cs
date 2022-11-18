using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tank : MonoBehaviour
{

    public GameObject Bullettrans,bullet;
    private bool shootbool;
    public int n = 3;
    public float waittime;
    public float repeatevery;
    private int bulletsnumb;
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("shoot",0, repeatevery);
        bulletsnumb = n;
    }
    private void shoot()
    {
        shootbool = true;
        bulletsnumb = n;
        StartCoroutine(ExampleCoroutine());
    }

    IEnumerator ExampleCoroutine()
    {
        if (shootbool)
        {
            if (bulletsnumb > 0)
            {
                for(int i = 0; i <= bulletsnumb; i++)
                { 

                GameObject ball = Instantiate(bullet, Bullettrans.transform.position, Bullettrans.transform.rotation);
                bulletsnumb--;
                yield return new WaitForSeconds(waittime);
                }
            }
            else
            {
                shootbool = false;
            }
        }
 
    }
    // Update is called once per frame
    void Update()
    {
       
    }
}

