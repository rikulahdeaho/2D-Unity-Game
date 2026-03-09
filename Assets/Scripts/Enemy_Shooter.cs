using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Shooter : MonoBehaviour
{
    public static Enemy_Shooter instance;

    public GameObject[] weapons;

    public LayerMask lmask;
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
    public Transform GunPos;
    public Transform targetPos;
    public GameObject bullet;
    private float fireRate = 4f;
    private bool isInRange = false;
    private float repelRange = 2f;
    public GameObject[] activeEnems;

    private void Awake()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        GameObject go = weapons[Random.Range(0, weapons.Length)].gameObject;
        Instantiate(go, GunPos.position, transform.rotation * Quaternion.Euler(0f, 0f, -90f), gameObject.transform.Find("Weapon").transform);

        if (EnemyRBs == null)
        {
            EnemyRBs = new List<Rigidbody2D>();
        }

        InvokeRepeating("UpdatePath", 0f, 1f);
        InvokeRepeating("CheckEnemies", 0f, 1f);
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


    private void CheckEnemies()
    {
        activeEnems = GameObject.FindGameObjectsWithTag("Enemy");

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

    private void Update()
    {
        foreach (GameObject enemy in activeEnems)
        {
            if (enemy != null)
            {
                float currentDistance = Vector2.Distance(transform.position, enemy.transform.position);

                if (currentDistance < 3.0f)
                {
                    Vector3 dist = transform.position - enemy.transform.position;
                    transform.position += dist * Time.deltaTime;
                }
            }
        }

        target = GameObject.FindGameObjectWithTag("Player").transform;

        Debug.DrawRay(bulletPos.position, targetPos.transform.position, Color.red);

        if (Vector2.Distance(transform.position, target.position) < 20f)
        {
            Vector2 p1 = bulletPos.position;
            Vector2 p2 = targetPos.position;
            Vector2 diff = p2 - p1;
            //RaycastHit2D hit = Physics2D.Raycast(p1, diff, diff.magnitude);
            RaycastHit2D[] hits;
            hits = Physics2D.RaycastAll(p1, diff, diff.magnitude);

            if (hits != null)
            {
                if (hits[0].collider.tag == "Player" || hits[0].collider.tag == "Weapon")
                {
                    fireRate = 2f;
                    isInRange = true;
                }
                else
                {
                    isInRange = false;
                }
            }

            //RaycastHit2D[] hit = Physics2D.LinecastAll(transform.position, target.position);

            //if (hit[1].transform.tag == "Player")
            //{
            //    Rotation();
            //}
            //else
            //{
            //    rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            //}
        }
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
        {
            Instantiate(bullet, bulletPos.position, transform.rotation);
        }

        yield return new WaitForSeconds(fireRate);
        StartCoroutine(Shoot());
    }
}
