using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    private float radius = 7;
    public int damage = 100;
    private ShakeManager sm;

    private void Start()
    {
        sm = GameObject.FindGameObjectWithTag("ShakeManager").GetComponent<ShakeManager>();
        sm.ExplosionShake();
    }

    private void Update()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (Collider2D hit in hits)
        {
            IDamageable damageable = hit.GetComponent<IDamageable>();
            if (damageable != null)
                damageable.TakeDamage(20);
        }
    }
}
