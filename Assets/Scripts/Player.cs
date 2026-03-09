using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour, IDamageable
{
    public PlayerWeaponManager pwm;

    private bool hit = true;
    public bool canPickUp = false;

    private Rigidbody2D rb2D;

    public float maxSpeed;
    public float speed;
    private Vector2 moveVelocity;

    public GameObject hitImapact;
    public GameObject healEffect;
    public GameObject ammoEffect;

    public bool shopping = false;

    public int maxHealth;
    public int health;
    public HealthBar healthbar;

    public LineRenderer lineRenderer;

    public bool joysticksActive;
    public Joystick joystickR;
    public Joystick joystickL;
    public Button ReloadBtn;

    public SpriteRenderer bodyPart;
    private Color defaultColor;
    private Color damageColor = Color.red;
    private Color healColor = new Color(0, 250, 0);
    private Animator anim;

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        lineRenderer = GetComponent<LineRenderer>();
        defaultColor = bodyPart.color;
        anim = GetComponent<Animator>();

        health = maxHealth;
        healthbar.SetMaxHealth(maxHealth);
    }

    private void Start()
    {
        joystickR.gameObject.SetActive(joysticksActive);
        joystickL.gameObject.SetActive(joysticksActive);
        ReloadBtn.gameObject.SetActive(joysticksActive);
    }

    private void Update()
    {
        if (joysticksActive)
        {
            if (joystickR.Vertical != 0f || joystickR.Horizontal != 0f)
                DrawCrosshair();
            else
                lineRenderer.enabled = false;
        }
    }

    private void FixedUpdate()
    {
        if (health > 0)
        {
            Movement();

            if (joysticksActive)
            {
                if (joystickR.Vertical != 0f || joystickR.Horizontal != 0f || joystickL.Horizontal != 0f || joystickL.Horizontal != 0f)
                    Rotation();
            }
            else
                Rotation();
        }
    }

    private void Rotation()
    {
        Vector2 dir;
        if (joysticksActive)
        {
            if (joystickR.Vertical == 0f && joystickR.Horizontal == 0f)
                dir = joystickL.Direction;
            else
            {
                dir = joystickR.Direction;
                pwm.aiming = true;
            }
        }
        else
            dir = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90;
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 10 * Time.deltaTime);
    }

    private void Movement()
    {
        Vector2 moveInput;

        if (joysticksActive)
            moveInput = new Vector2(joystickL.Horizontal, joystickL.Vertical);
        else
            moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        moveVelocity = moveInput.normalized * speed;
        rb2D.MovePosition(rb2D.position + moveVelocity * Time.fixedDeltaTime);
    }

    IEnumerator HitBoxOff()
    {
        hit = false;
        yield return new WaitForSeconds(1f);
        hit = true;
    }

    private void OnCollisionEnter2D(Collision2D target)
    {
        if (target.gameObject.tag == "Enemy" && hit == true)
            TakeDamage(1);
    }

    private void OnTriggerEnter2D(Collider2D target)
    {
        if (target.gameObject.tag == "EnemyBullet")
            TakeDamage(1);
    }

    public void TakeDamage(int amount)
    {
        if (hit == true)
        {
            StartCoroutine(HitBoxOff());
            Instantiate(hitImapact, transform.position, Quaternion.identity);
            StartCoroutine(DamageColor());
            health = health - amount;
            healthbar.SetHealth(health);

            if (health < 1)
                StartCoroutine(Death());
        }
    }

    private IEnumerator DamageColor()
    {
        bodyPart.color = damageColor;
        yield return new WaitForSeconds(0.05f);
        bodyPart.color = defaultColor;
    }

    private IEnumerator Death()
    {
        Time.timeScale = 0;
        yield return new WaitForSecondsRealtime(2);
        SceneManager.LoadScene("Menu", LoadSceneMode.Single);
        Time.timeScale = 1;
    }

    public void Heal(int amount)
    {

        if (health < maxHealth)
        {
            int futureHealth = health + amount;

            if (futureHealth > maxHealth)
                health = maxHealth;
            else
                health = health + amount;

            healthbar.SetHealth(health);
            StartCoroutine(HealColor());
            Instantiate(healEffect, transform.position, Quaternion.identity);
        }
    }

    private IEnumerator HealColor()
    {
        bodyPart.color = healColor;
        yield return new WaitForSeconds(0.05f);
        bodyPart.color = defaultColor;
    }

    public void ChangeSpeed()
    {
        speed = maxSpeed - pwm.currentWeapon.speedReduction;
    }

    private void DrawCrosshair()
    {
        //    lineRenderer.enabled = true;
        //    float spread = -currentWeapon.spread + currentWeapon.spread;
        //    Vector3 sp = transform.position;
        //    Vector3 ep = testTarget.position;
        //    lineRenderer.SetPosition(0, sp);
        //    lineRenderer.SetPosition(1, ep);
        //    lineRenderer.startWidth = 1f;
        //    lineRenderer.endWidth = 2;
    }
}
