using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemsPickUp : MonoBehaviour
{
    public Item items;
    public GameObject box;
    private Inventory inventory;
    private Player player;
    public GameObject itemButton;

    private void Start()
    {
        inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<Inventory>();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
    }

    private void OnTriggerEnter2D(Collider2D target)
    {
        if (target.tag == "Player")
        {
            if (items.itemType == Item.ItemTypes.Heal)
            {
                if (player.health != player.maxHealth)
                {
                    target.GetComponent<Player>().Heal(items.heal);
                    //target.GetComponent<Player>().health += items.heal;
                    Destroy(this.gameObject);
                }
            }
            if (items.itemType == Item.ItemTypes.Ammo)
            {
                target.GetComponent<Player>().pwm.Bullets += items.ammo;
                Instantiate(player.ammoEffect, player.transform.position, Quaternion.identity);
                Destroy(this.gameObject);
            }
            if (items.itemType == Item.ItemTypes.Rocket)
            {
                target.GetComponent<Player>().pwm.Rockets += items.ammo;
                Instantiate(player.ammoEffect, player.transform.position, Quaternion.identity);
                Destroy(this.gameObject);
            }

            if (items.itemType == Item.ItemTypes.Special)
            {
                if (inventory.isFull[3] == false)
                {
                    inventory.isFull[3] = true;
                    Instantiate(itemButton, inventory.slots[3].transform, false);
                    player.pwm.SpecialItem = gameObject;
                    gameObject.transform.SetParent(player.transform);
                    gameObject.SetActive(false);
                }
            }

        }
    }
}
