using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestDot : MonoBehaviour
{
    [Header("Points for line 1")]
    public Vector2 pointA;
    public Vector2 pointB;
    private Player player; 

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
    }

    void Update()
    {
        if (player.pwm.aiming == true)
        {
            pointB = player.pwm.testTarget.transform.position;
            pointA = player.pwm.Pipe.transform.position;

            DottedLine.DottedLine.Instance.DrawDottedLine(pointA, pointB);
        }
    }
}
