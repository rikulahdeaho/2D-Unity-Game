using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy_Health : MonoBehaviour, IDamageable
{
    public float health;
    public int scoreReward;
    public GameObject corpse;
    public GameObject death;

    public SpriteRenderer bodyPart;
    private Color defaultColor;
    private Color damageColor = new Color(255, 0, 0);

    //Items
    public GameObject[] items;

    private float thrust = 15.0f;

    private void Start()
    {
        defaultColor = bodyPart.color;
    }

    private void Update()
    {
        if (health < 1)
        {
            GameplayManager.instance.AddScore(scoreReward, 1, 10);
            Destroy(this.gameObject);
            Instantiate(corpse, transform.position, Quaternion.identity);
            Instantiate(death, transform.position, Quaternion.identity);

            Vector2 newpos = PrefabDropManager.Instance.Spawn(transform.position, null);

            float i = Random.value;
            if (i <= 0.15)
            {
                Instantiate(items[Random.Range(0, items.Length)], newpos, Quaternion.identity);
            }
        }

        //if (GameplayManager.instance.roundEnded == true)
        //{
        //    Destroy(gameObject);
        //}
    }

    private IEnumerator DamageColor()
    {
        bodyPart.color = damageColor;
        yield return new WaitForSeconds(0.05f);
        bodyPart.color = defaultColor;
    }

    public void TakeDamage(int damage)
    {
        StartCoroutine(DamageColor());
        health -= damage;
    }

    private void OnTriggerEnter2D(Collider2D target)
    {
        if (target.tag == "Bullet" || target.tag == "EnemyBullet")
        {
            TakeDamage(GameObject.Find("Player").GetComponent<Player>().pwm.currentWeapon.damage);
            Destroy(target.gameObject);
        }
        if (target.tag == "Weapon")
        {
            if (target.GetComponent<InventoryPickUp>().weapon.type == "Melee")
            {
                TakeDamage(GameObject.Find("Player").GetComponent<Player>().pwm.currentWeapon.damage);
                gameObject.GetComponent<Rigidbody2D>().AddForce(transform.up * thrust, ForceMode2D.Impulse);
            }
        }
    }
}
