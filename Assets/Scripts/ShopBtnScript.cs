using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopBtnScript : MonoBehaviour
{
    public Text PriceTxt;

    private int playerMoney;
    public ShopScript SS;
    public GameObject prefab;
    public int price;
    public string type;

    public int total;
    public ShopItems[] items;

    private void Start()
    {
        PriceTxt.text = $"${price}";
        playerMoney = GameplayManager.instance.money;   
    }

    public void Buy()
    {
        playerMoney = GameplayManager.instance.money;

        if (playerMoney >= price)
        {
            if (type == "Random")
            {
                int randNum = Random.Range(0, total);
                for (int i = 0; i < items.Length; i++)
                {
                    if (randNum <= items[i].Chance)
                    {
                        GameplayManager.instance.money = playerMoney - price;
                        GameplayManager.instance.moneyText.text = GameplayManager.instance.money.ToString("$ " + "0");
                        SS.DropWeapon(items[i].Prefab);
                        return;
                    }
                    else
                    {
                        randNum -= items[i].Chance;
                    }
                }
            }
            else
                SS.DropWeapon(prefab);

            GameplayManager.instance.money = playerMoney - price;
            GameplayManager.instance.moneyText.text = GameplayManager.instance.money.ToString("$ " + "0");
        }
        else if (playerMoney < price)
        {
            print("Ei tarpeeksi Rahaa");
        }
    }
}
