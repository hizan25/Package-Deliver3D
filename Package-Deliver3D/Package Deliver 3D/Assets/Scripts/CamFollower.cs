using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamFollower : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform target;
    public float speed = 0.125f;
    public Vector3 offset;
    public static CamFollower instance;
    void Awake()
    {
        if (!instance)
            instance = this;
    }
    void Start()
    {
        offset = this.transform.position - Vehicle.instance.stockPlacement.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 desiredposition = Vehicle.instance.stockPlacement.transform.position + offset;
        Vector3 camposition = Vector3.Lerp(desiredposition, transform.position, speed * Time.deltaTime);
        transform.position = camposition;
    }
}
