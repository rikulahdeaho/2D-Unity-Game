using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SlotItem : MonoBehaviour
{
    private Player player;
    private int i;

    public bool SpecialItem = false;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        i = transform.GetComponentInParent<InventorySlot>().i;
    }

    public void Use()
    {
        if (player.pwm.reloading == false && SpecialItem == false)
        {
            player.pwm.SwitchWeapon(i);
        }
    }
}
