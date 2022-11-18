using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamParent : MonoBehaviour
{
    // Start is called before the first frame update
    public static CamParent instance;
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
        
    }
}
