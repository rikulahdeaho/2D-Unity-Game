using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryPickUp : MonoBehaviour
{
    private Inventory inventory;
    private Player player;
    public GameObject itemButton;
    private GameObject WpPrefab;
    public Weapon weapon;
    public int curAmmo;

    private void Start()
    {
        inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<Inventory>();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        WpPrefab = gameObject;

        curAmmo = weapon.magSize;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player.canPickUp = true;
            PickUp();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        player.canPickUp = false;
    }

    public void PickUp()
    {
        for (int i = 0; i < inventory.slots.Length - 1; i++)
        {
            if (inventory.isFull[i] == false)
            {
                inventory.isFull[i] = true;
                player.pwm.PickUpWeapon(weapon, WpPrefab);
                Instantiate(itemButton, inventory.slots[i].transform, false);
                break;
            }
        }
    }
}
