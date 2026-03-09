using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MM_Enemy_Health : MonoBehaviour
{
    public float health;

    public SpriteRenderer bodyPart;
    private Color defaultColor;
    private Color damageColor = new Color(255, 0, 0);

    //Items
    public GameObject[] items;

    private void Start()
    {
        defaultColor = bodyPart.color;
    }

    private void Update()
    {
        if (health < 1)
        {
            Destroy(this.gameObject);
        }
    }

    private IEnumerator DamageColor()
    {
        bodyPart.color = damageColor;
        yield return new WaitForSeconds(0.05f);
        bodyPart.color = defaultColor;
    }

    private void OnTriggerEnter2D(Collider2D target)
    {
        if (target.tag == "EnemyBullet")
        {
            StartCoroutine(DamageColor());
            health -= 10;
            Destroy(target.gameObject);
        }
    }
}
