using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BounceCounter : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    int bounceCount = 0;
    void OnTriggerEnter (Collider other)
    {
        bounceCount += 1;
        print("Sphere has bounced " + bounceCount + " time(s).");
    }
}
