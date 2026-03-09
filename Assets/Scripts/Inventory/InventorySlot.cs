using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventorySlot : MonoBehaviour
{
    private Inventory inventory;
    private Player player;
    public int i;

    private void Start()
    {
        inventory = GameObject.FindGameObjectWithTag("Player").GetComponent<Inventory>();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
    }

    private void Update()
    {
        if (transform.childCount <= 1)
        {
            inventory.isFull[i] = false;
        }
    }

    public void DropItem()
    {
        if (transform.childCount == 2)
        {
            player.pwm.DropWeapon(i);
            Destroy(gameObject.transform.GetChild(1).gameObject);
        }
    }

    public void DropSpecialItem()
    {
        if (transform.childCount == 2)
        {
            Destroy(gameObject.transform.GetChild(1).gameObject);
            player.pwm.SpecialItem = null;
        }
    }
}