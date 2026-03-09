using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponRotate : MonoBehaviour
{
    public Transform player;

    private void Start()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        if (transform.IsChildOf(player))
        {
            if (player.rotation.z < 0)
                transform.localEulerAngles = new Vector3(180, transform.localRotation.y, transform.localRotation.z);
            else
                transform.localEulerAngles = new Vector3(0, transform.localRotation.y, transform.localRotation.z);
        }
    }
}
