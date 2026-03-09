using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class Enemy_AI : MonoBehaviour
{
    private Transform target;
    private List<Rigidbody2D> EnemyRBs;

    public float speed = 400f;
    public float nextWaypointDistance = 3f;
    private Path path;
    private Seeker seeker;
    private Rigidbody2D rb;
    int currentWaypoint = 0;
    bool reachedEndOfPath = false;

    public Transform bulletPos;
    public GameObject bullet;
    private float fireRate = 4f;
    private bool isInRange = false;
    private float repelRange = 2f;

    private void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();

        if (EnemyRBs == null)
        {
            EnemyRBs = new List<Rigidbody2D>();
        }

        InvokeRepeating("UpdatePath", 0f, 1f);
        StartCoroutine(Shoot());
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
        target = GameObject.FindGameObjectWithTag("Player").transform;

        if (Vector2.Distance(transform.position, target.position) > 20f)
        {
            isInRange = false;
        }

        else if (Vector2.Distance(transform.position, target.position) > 10f)
        {
            fireRate = 3f;
            isInRange = true;
        }

        else if (Vector2.Distance(transform.position, target.position) > 5f)
        {
            fireRate = 2f;
            isInRange = true;
        }

        else
            isInRange = true;

    }

    private void FixedUpdate()
    {
        Rotation();

        if (path == null)
            return;

        if (currentWaypoint >= path.vectorPath.Count)
        {
            reachedEndOfPath = true;
            return;
        }
        else
            reachedEndOfPath = false;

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

    private IEnumerator Shoot()
    {
        if (isInRange)
            Instantiate(bullet, bulletPos.position, transform.rotation);

        yield return new WaitForSeconds(fireRate);
        StartCoroutine(Shoot());
    }
}
