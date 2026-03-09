using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Machinegunner : MonoBehaviour
{
    public static Enemy_Machinegunner instance;

    public Weapon[] weapons;
    public Weapon currentWeapon;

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

    private void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();

        currentWeapon = weapons[Random.Range(0, weapons.Length)];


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

    public void DropWeapon()
    {
        //Vector2 pos = this.gameObject.transform.position;
        //Vector2 newPos = Random.insideUnitCircle * 4 + pos;
        //Instantiate(currentWeapon.prefab, newPos, Quaternion.identity);
    }

    private void Update()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;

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
            Instantiate(bullet, bulletPos.position, transform.rotation);

        yield return new WaitForSeconds(0.25f);
        StartCoroutine(Shoot());
    }
}
