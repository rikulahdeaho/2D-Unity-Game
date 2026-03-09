using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

[System.Serializable]
public class ShopItems
{
    public GameObject Item;
    public GameObject Prefab;
    public int Price;
    public int Chance;
}

public class ShopScript : MonoBehaviour
{
    public bool isInRange = false;
    public GameObject container;
    private GameObject ItemContainer;
    public Text Title;
    public string titleTxt;
    public ShopItems[] itemit;
    private Player player;

    //Hidee kaikki muut paitsi ensimmäisen Itemin
    public bool RandomItem = false;

    //Drop
    public Collider2D[] colliders;
    public float radius = 15f;


    private List<int> table = new List<int>();
    public int total;


    [SerializeField]
    List<float> positions = new List<float>();

    private void Start()
    {
        if (RandomItem == true)
        {
            for (int i = 0; i < itemit.Length; i++)
            {
                table.Add(itemit[i].Chance);
            }

            foreach (var item in table)
            {
                total += item;
            }
        }
    }
    private void Update()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();

        if (Input.GetKeyDown(KeyCode.E))
        {
            OpenShop();
        }
    }

    public void OpenShop()
    {
        if (isInRange)
        {
            player.shopping = true;
            container.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isInRange = true;
            ItemContainer = container.transform.Find("Items").gameObject;
            Title.text = titleTxt;

            if (RandomItem == false)
            {
                for (int i = 0; i < itemit.Length; i++)
                {
                    itemit[i].Item.GetComponent<ShopBtnScript>().price = itemit[i].Price;
                    itemit[i].Item.GetComponent<ShopBtnScript>().SS = gameObject.GetComponent<ShopScript>();
                    itemit[i].Item.GetComponent<ShopBtnScript>().prefab = itemit[i].Prefab;
                    Instantiate(itemit[i].Item, ItemContainer.transform, false);
                }
            }
            else if(RandomItem == true)
            {
                itemit[0].Item.GetComponent<ShopBtnScript>().price = itemit[0].Price;
                itemit[0].Item.GetComponent<ShopBtnScript>().SS = gameObject.GetComponent<ShopScript>();
                itemit[0].Item.GetComponent<ShopBtnScript>().prefab = itemit[0].Prefab;
                itemit[0].Item.GetComponent<ShopBtnScript>().total = total;
                itemit[0].Item.GetComponent<ShopBtnScript>().items = itemit;
                Instantiate(itemit[0].Item, ItemContainer.transform, false);
            }
            player.shopping = true;
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isInRange = false;
            container.SetActive(false);
            player.shopping = false;
            if (ItemContainer != null)
            {
                foreach (Transform item in ItemContainer.transform)
                {
                    Destroy(item.gameObject);
                }
            }
        }
    }



    public void DropWeapon(GameObject Prefab)
    {
        Vector3 newPos = PrefabDropManager.Instance.Spawn(transform.position, positions);
        Instantiate(Prefab, newPos, Quaternion.identity);
    }
}
