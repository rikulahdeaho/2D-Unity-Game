using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Bullet : MonoBehaviour
{
    public float speed = 60f;
    private Rigidbody2D rb;

    public string Tag;
    public float offset;

    private Transform target;
    private Vector3 targetPos;
    private Vector3 thisPos;
    private float angle;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        target = GameObject.FindGameObjectWithTag("Player").gameObject.transform;
    }

    private void Start()
    {
        rb.velocity = transform.up * -speed;
        Destroy(this.gameObject, 8);

        targetPos = target.position;
        thisPos = transform.position;
        targetPos.x = targetPos.x - thisPos.x;
        targetPos.y = targetPos.y - thisPos.y;
        angle = Mathf.Atan2(targetPos.y, targetPos.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle + offset));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Wall")
        {
            GameObject ip = collision.GetComponent<WallScript>().Impact;
            Instantiate(ip, transform.position, Quaternion.identity);

            Destroy(this.gameObject);
        }
    }
}
