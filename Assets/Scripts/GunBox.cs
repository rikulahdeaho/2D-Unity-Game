using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GunBox : MonoBehaviour
{
    private int playerMoney;
    public int price;

    public GameObject[] weapons;

    public string texti;
    public Text interActText;

    //WeaponDrop
    public Collider2D[] colliders;
    public float radius = 15f;

    private void Start()
    {
        interActText.text = "";
    }

    public void PrintText()
    {
        interActText.text = $"{texti} {price}";
    }

    public void ClearText()
    {
        interActText.text = "";
    }

    public void BuyWeapon()
    {
        playerMoney = GameplayManager.instance.money;

        if (playerMoney >= price)
        {
            GameObject weapon = weapons[Random.Range(0, weapons.Length)];
            DropWeapon(weapon);

            GameplayManager.instance.money = playerMoney - price;
            GameplayManager.instance.moneyText.text = GameplayManager.instance.money.ToString("0" + " $");
        }
        else
        {
            interActText.text = "Ei tarpeeksi rahaa";
        }
    }

    public void BuyHeal()
    {
        playerMoney = GameplayManager.instance.money;

        int health = FindObjectOfType<Player>().health;
        int maxHealth = FindObjectOfType<Player>().maxHealth;

        if (playerMoney >= price && maxHealth > health)
        {
            FindObjectOfType<Player>().Heal(5);

            GameplayManager.instance.money = playerMoney - price;
            GameplayManager.instance.moneyText.text = GameplayManager.instance.money.ToString("0" + " $");
        }
        else
        {
            interActText.text = "Ei tarpeeksi rahaa";
        }
    }

    public void BuyAmmo()
    {
        playerMoney = GameplayManager.instance.money;

        if (playerMoney >= price)
        {
            FindObjectOfType<Player>().pwm.extraAmmo += 100;

            GameplayManager.instance.money = playerMoney - price;
            GameplayManager.instance.moneyText.text = GameplayManager.instance.money.ToString("0" + " $");
        }
        else
        {
            interActText.text = "Ei tarpeeksi rahaa";
        }
    }

    public void DropWeapon(GameObject Weapon)
    {
        print(Weapon);
        Vector2 newPos = Vector2.zero;
        bool canSpawnHere = false;
        int safety = 0;

        while (!canSpawnHere)
        {
            Vector2 playerPos = gameObject.transform.position;
            newPos = Random.insideUnitCircle * 4 + playerPos;
            canSpawnHere = PreventOverlap(newPos);

            if (canSpawnHere)
                break;

            safety++;

            if (safety > 30)
                break;
        }

        Instantiate(Weapon, newPos, Quaternion.identity);
        Weapon.transform.Find("Hand1").gameObject.SetActive(false);
        Weapon.transform.Find("Hand2").gameObject.SetActive(false);
    }

    private bool PreventOverlap(Vector3 spawnPos)
    {
        colliders = Physics2D.OverlapCircleAll(transform.position, radius);

        for (int i = 0; i < colliders.Length; i++)
        {
            Vector3 centerPoint = colliders[i].bounds.center;
            float width = colliders[i].bounds.extents.x;
            float height = colliders[i].bounds.extents.y;

            float leftExtent = centerPoint.x - width;
            float rightExtent = centerPoint.x + width;
            float lowerExtent = centerPoint.y - height;
            float upperExtent = centerPoint.y + height;

            if (spawnPos.x >= leftExtent && spawnPos.x <= rightExtent && spawnPos.y >= lowerExtent && spawnPos.y <= upperExtent)
                return false;
        }

        return true;
    }

}
