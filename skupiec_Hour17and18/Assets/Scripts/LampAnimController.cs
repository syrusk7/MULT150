using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LampAnimController : MonoBehaviour
{

    Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            animator.SetTrigger("ColorChange");
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            animator.SetTrigger("Scale");
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            animator.SetTrigger("Rotate");
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            animator.SetTrigger("Hover");
        }
    }
}
