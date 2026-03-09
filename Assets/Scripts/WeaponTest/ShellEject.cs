using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShellEject : MonoBehaviour
{
    public GameObject shell;

    void Update()
    {
        if (Input.GetButton("Fire1"))
        {
            Instantiate(shell, transform.position, Quaternion.identity);
        }
    }
}
