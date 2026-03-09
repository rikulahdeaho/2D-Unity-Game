using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MM_Enemy : MonoBehaviour
{
    private Transform target;

    public float speed = 400f;
    public float nextWaypointDistance = 3f;
    private Path path;
    private Seeker seeker;
    private Rigidbody2D rb;
    private Rigidbody2D Targetrb;
    int currentWaypoint = 0;

    public GameObject[] activeEnems;

    private void Start()
    {
        Time.timeScale = 1f;
        target = GameObject.FindGameObjectWithTag("AIPlayer").transform;
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();
        Targetrb = target.gameObject.GetComponent<Rigidbody2D>();
        InvokeRepeating("UpdatePath", 0f, 1f);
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

    private void Update()
    {
        activeEnems = GameObject.FindGameObjectsWithTag("Enemy");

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
    }

    private void FixedUpdate()
    {
        Rotation();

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
        Vector2 direction = (Targetrb.position - rb.position).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90;
        rb.rotation = angle;
    }
}
