using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public bool[] isFull;
    public GameObject[] slots;

    private Color Default = Color.gray;
    private Color Selected = Color.cyan;

    public void ChangeColorToDefault(int i)
    {
        //slots[i].GetComponent<Image>().color = Default;
        slots[i].transform.GetChild(0).gameObject.SetActive(false);
    }

    public void ChangeSlotColor(int i)
    {
        //slots[i].GetComponent<Image>().color = Selected;
        slots[i].transform.GetChild(0).gameObject.SetActive(true);
    }
}
