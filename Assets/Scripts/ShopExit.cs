using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopExit : MonoBehaviour
{
    private Player player;
    public GameObject container;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
    }

    public void Onclick()
    {
        player.shopping = false;
    }

    public void Onclickerings()
    {
        container.SetActive(true);
        player.shopping = true;
    }
}
