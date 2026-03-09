using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InteractButtonManager : MonoBehaviour
{
    public Button button;
    public Text texti;
    [SerializeField]
    private Player player;

    private void Start()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        }
    }


    private void Update()
    {
        if (player.shopping == true)
        {
            button.gameObject.SetActive(true);
            texti.text = "Open Shop";
            button.onClick.AddListener(() => Shop());
        }
        else
        {
            button.gameObject.SetActive(false);
        }
    }

    private void Shop()
    {
        FindClosestGO("Shop").GetComponent<ShopScript>().OpenShop();
    }

    private GameObject FindClosestGO(string tag)
    {
        GameObject[] gos;
        gos = GameObject.FindGameObjectsWithTag(tag);
        GameObject closest = null;
        float distance = Mathf.Infinity;
        Vector3 position = player.transform.position;
        foreach (GameObject go in gos)
        {
            Vector3 diff = go.transform.position - position;
            float curDistance = diff.sqrMagnitude;
            if (curDistance < distance)
            {
                closest = go;
                distance = curDistance;
            }
        }
        return closest;
    }
}
