using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DoorKickDown : MonoBehaviour
{
    public bool isInRange = false;
    public KeyCode interactKey;
    public UnityEvent interactAction;

    public GameObject KickedDownDoor;
    public GameObject Roof;
    public GameObject Enemy;

    public Vector2 spawnPos1, spawnPos2, spawnPos3, spawnPos4, spawnPos5, spawnPos6;
    //public List<Vector3> spawnpoints = new List<Vector3>();

    public void Update()
    {
        if (isInRange && Input.GetKeyDown(interactKey))
        {
            StartCoroutine(MakeShitHappen());
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isInRange = true;
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isInRange = false;
        }
    }

    private IEnumerator MakeShitHappen()
    {
        Instantiate(KickedDownDoor, this.gameObject.transform.position + new Vector3(2f, -0.4f, 0f), Quaternion.Euler(0, 0, -20));
        //meni moti foreach loopin kans ni ny o tälläne väliaikaisesti
        Instantiate(Enemy, spawnPos1, Quaternion.identity);
        Instantiate(Enemy, spawnPos2, Quaternion.identity);
        Instantiate(Enemy, spawnPos3, Quaternion.identity);
        Instantiate(Enemy, spawnPos4, Quaternion.identity);
        Instantiate(Enemy, spawnPos5, Quaternion.identity);
        Instantiate(Enemy, spawnPos6, Quaternion.identity);
        Destroy(Roof);
        yield return new WaitForSeconds(0.1f);
        Destroy(this.gameObject);
    }
}
