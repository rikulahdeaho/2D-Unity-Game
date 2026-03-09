using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemUse : MonoBehaviour
{

    public void MotiDrink()
    {
        Player player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();

        if (player.health < player.maxHealth)
        {
            StartCoroutine(StartMotiDrink(player));
        }
    }

    private IEnumerator StartMotiDrink(Player player)
    {
        if (player.health < player.maxHealth)
        {
            for (int i = 0; i < 20; i++)
            {
                Debug.Log(i++);
                player.Heal(1);
                yield return new WaitForSeconds(1f);
            }
            Destroy(gameObject);
            Destroy(player.pwm.SpecialItem);
        }
    }
}
