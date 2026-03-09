using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    GameObject player;
    private float speed;
    private Vector2 dir;

    public GameObject blood;
    public GameObject wallImpact;
    private readonly float rotationSpeed = 2f;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        speed = player.GetComponent<Player>().pwm.currentWeapon.speed;
        int sp = player.GetComponent<Player>().pwm.currentWeapon.spread;

        Vector3 spread = new Vector3(Random.Range(-sp, sp), Random.Range(-sp, sp), 0);
        dir = GameObject.Find("Dir").transform.position + spread;

        transform.position = player.GetComponent<Player>().pwm.Pipe.transform.position;
        Destroy(this.gameObject, 7);
    }

    private void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, dir, speed * Time.deltaTime);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Wall")
        {
            GameObject ip = collision.GetComponent<WallScript>().Impact;
            Instantiate(ip, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }

        if (collision.gameObject.tag == "Enemy")
        {
            Destroy(this.gameObject);
            Instantiate(blood, transform.position, Quaternion.identity);
        }
    }
}
