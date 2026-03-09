using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShakeManager : MonoBehaviour
{
    public Animator animator;

    //Static Property with backing field
    private static ShakeManager instance;
    public static ShakeManager Instance
    {
        get
        {
            if (instance == null)
                instance = FindObjectOfType<ShakeManager>();
            return instance;
        }
    }

    public void CamShake()
    {
        int i = Random.Range(1, 3);
        if (i == 1)
            animator.SetTrigger("Shake");
        else
            animator.SetTrigger("Shake2");
    }

    public void ExplosionShake()
    {
        animator.SetTrigger("ExpShake");
    }

}
