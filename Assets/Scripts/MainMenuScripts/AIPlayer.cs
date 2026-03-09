using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIPlayer : MonoBehaviour
{
    public static AIPlayer instance;

    //Gun Stuff
    public GameObject muzzleflash;
    public GameObject CurrentWeapon;
    private BlowBack BB;

    public string enemyTag = "Enemy";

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
    public Transform targetPos;
    public GameObject bullet;
    private float fireRate = 4f;
    private bool isInRange = false;
    private float repelRange = 2f;
    public GameObject[] activeEnems;

    private void Start()
    {
        //target = GameObject.FindGameObjectWithTag("Enemy").transform;
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();

        InvokeRepeating("UpdateTarget", 0f, 0.5f);

        BB = CurrentWeapon.GetComponent<BlowBack>();

        if (EnemyRBs == null)
        {
            EnemyRBs = new List<Rigidbody2D>();
        }

        InvokeRepeating("UpdatePath", 0f, 1f);
        StartCoroutine(Shoot());
    }

    private void UpdatePath()
    {
        if (seeker.IsDone() && target != null)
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
        if (target == null)
        {
            return;
        }
        //target = GameObject.FindGameObjectWithTag("Enemy").transform;
        activeEnems = GameObject.FindGameObjectsWithTag("Enemy");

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
                fireRate = 2f;
                isInRange = true;
                /*
                if (hits[0].collider.tag == "Enemy" || hits[0].collider.tag == "Weapon")
                {
                    fireRate = 2f;
                    isInRange = true;
                }
                else
                {
                    isInRange = false;
                }
                */
            }
            else
            {
                isInRange = false;
            }
        }
    }

    private void UpdateTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
        float shortestDistance = Mathf.Infinity;
        GameObject nearestEnemy = null;

        foreach(GameObject enemy in enemies)
        {
            float distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);
            if (distanceToEnemy < shortestDistance)
            {
                shortestDistance = distanceToEnemy;
                nearestEnemy = enemy;
            }
        }

        if(nearestEnemy !=null)
        {
            target = nearestEnemy.transform;
        }
        else
        {
            target = null;
        }
    }

    private void FixedUpdate()
    {
        if(target != null)
        {
            Rotation();
        }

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
            Instantiate(muzzleflash, bulletPos.position, Quaternion.identity);
            BB.BlowBackFunction();
        }

        yield return new WaitForSeconds(0.25f);
        StartCoroutine(Shoot());
    }
}
