using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallScript : MonoBehaviour
{
    public GameObject Impact;

    public void SpawnImpact(){
        Instantiate(Impact, transform.position, Quaternion.identity);
        print(Impact.name);
    }
}
