using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Melee : MonoBehaviour
{
    private Transform target;

    public float speed = 400f;
    public float nextWaypointDistance = 3f;
    private Path path;
    private Seeker seeker;
    private Rigidbody2D rb;
    int currentWaypoint = 0;

    public Transform attackPos;
    public LayerMask whatAreEnemies;
    private float nextTimeToFire = 0;

    public GameObject[] activeEnems;

    private void Start()
    {
        Time.timeScale = 1f;
        target = GameObject.FindGameObjectWithTag("Player").transform;
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();

        InvokeRepeating("UpdatePath", 0f, 1f);
        InvokeRepeating("CheckEnemies", 0f, 0.5f);

    }

    private void UpdatePath()
    {
        if (seeker.IsDone())
        {
            seeker.StartPath(rb.position, target.position, OnPathComplete);
        }
    }

    private void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWaypoint = 0;
        }
    }

    private void CheckEnemies()
    {
        activeEnems = GameObject.FindGameObjectsWithTag("Enemy");
    }

    private void Update()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;

        if (Vector2.Distance(transform.position, target.position) < 2f)
        {
            FindObjectOfType<Player>().TakeDamage(1);
        }

        foreach (GameObject enemy in activeEnems)
        {
            if (enemy != null)
            {
                float currentDistance = Vector2.Distance(transform.position, enemy.transform.position);

                if (currentDistance < 2.0f)
                {
                    Vector3 dist = transform.position - enemy.transform.position;
                    transform.position += dist * Time.deltaTime;
                }
            }
        }

        if (Vector2.Distance(transform.position, target.position) < 20f)
        {
            RaycastHit2D[] hit = Physics2D.LinecastAll(transform.position, target.position);

            if (hit[1].transform.tag == "Player")
            {
                Rotation();
            }
            else
            {
                rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            }
        }
    }

    private void FixedUpdate()
    {
        if (path == null)
            return;

        if (currentWaypoint >= path.vectorPath.Count)
        {
            return;
        }

        Vector2 direction = ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;
        Vector2 force = direction * speed * Time.fixedDeltaTime;

        rb.AddForce(force);

        float distance = Vector2.Distance(rb.position, path.vectorPath[currentWaypoint]);

        if (distance < nextWaypointDistance)
            currentWaypoint++;

    }

    private void Rotation()
    {
        Vector2 direction = (target.gameObject.GetComponent<Rigidbody2D>().position - rb.position).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90;
        rb.rotation = angle;
    }

}
