using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingEffect : Effect
{
    public bool randomForce = false;
    Rigidbody rb;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    public override void Start()
    {
        base.Start();
        if (randomForce)
        {
            rb.AddForce(Random.rotation * new Vector3(Random.Range(-1f,1f),0,0) * Time.deltaTime * 10000, ForceMode.Impulse);
        }
    }
}
