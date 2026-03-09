using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponPickUp : MonoBehaviour
{
    public Weapon weapon;
    private Weapon oldWeapon;
    private GameObject OldGun;

    private void OnTriggerEnter2D(Collider2D target)
    {
        //if (target.tag == "Player")
        //{
        //    oldWeapon = target.GetComponent<Player>().currentWeapon;
        //    OldGun = FindObjectOfType<Player>().Weapon;
        //    if (oldWeapon != weapon)
        //    {
        //        this.gameObject.transform.parent = FindObjectOfType<Player>().transform;
        //        target.GetComponent<Player>().currentWeapon = weapon;
        //        target.GetComponent<Player>().Weapon = this.gameObject;
        //        target.GetComponent<Player>().ammo = this.gameObject.GetComponent<WeaponStat>().curAmmo;

        //        if (target.GetComponent<Player>().currentWeapon != weapon || target.GetComponent<Player>().currentWeapon != null)
        //        {
        //            DropWeapon(oldWeapon);
        //        }

        //        //target.transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = weapon.curWeaponSpr;
        //        //Destroy(this.gameObject);
        //    }
        //    else
        //    {
        //        target.GetComponent<Player>().extraAmmo += Random.Range(10, 90);
        //        Destroy(this.gameObject);
        //    }
        //}
    }

    public void DropWeapon(Weapon weapon)
    {
        //Vector2 playerPos = GameObject.FindGameObjectWithTag("Player").gameObject.transform.position;
        //Vector2 newPos = Random.insideUnitCircle * 4 + playerPos;

        //this.gameObject.GetComponent<WeaponStat>().curAmmo = FindObjectOfType<Player>().pwm.ammo;


        //print(OldGun.name);

        //if (weapon.name != "Fists")
        //    OldGun.gameObject.transform.SetParent(null);


        ////Instantiate(weapon.prefab, newPos, Quaternion.identity);
    }
}
