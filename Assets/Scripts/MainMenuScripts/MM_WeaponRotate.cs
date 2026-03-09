using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MM_WeaponRotate : MonoBehaviour
{
    public Transform AIplayer;

    private void Start()
    {
        AIplayer = GameObject.FindGameObjectWithTag("AIPlayer").transform;
    }

    private void Update()
    {
        if (transform.IsChildOf(AIplayer))
        {
            if (AIplayer.rotation.eulerAngles.z > 180)
            {
                transform.localEulerAngles = new Vector3(transform.localRotation.x, 180, -90);
            }
            else
            {
                transform.localEulerAngles = new Vector3(transform.localRotation.x, 0, -90);
            }
        }
    }
}
