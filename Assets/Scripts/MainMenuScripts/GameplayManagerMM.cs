using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameplayManagerMM : MonoBehaviour
{
    public static GameplayManagerMM instance;

    //public int money;

    //private int score;
    //private int kills;
    //private int waveNum;

    //public int reqKills = 5;

    public bool spawn = true;

    private float spawnRadius = 25;
    public GameObject[] enemies;
    public GameObject[] activeEnems;
    //public Wave[] wave;

    public Transform[] spawnPoints;

    //public Text moneyText;
    //public Text waveText;
    //public Text KillsLeftText;

    private void Awake()
    {
        instance = this;

        //reqKills = reqKills + 0;
    }

    private void Start()
    {
        //moneyText.text = money.ToString("0" + " $");
        StartCoroutine(SpawnEnemies());
        //waveNum = 0;
    }
    /*
    private void Update()
    {
        activeEnems = GameObject.FindGameObjectsWithTag("Enemy");
        if (activeEnems.Length < 6 && activeEnems.Length > 0)
            KillsLeftText.text = activeEnems.Length.ToString("0 " + "Kills Left");
        else
            KillsLeftText.text = "";

        if (kills >= reqKills)
        {
            int i = waveNum + 1;
            waveText.text = i + " Wave Completed";
            StartCoroutine(UpgradeWave());
        }

    }
    */
    /*
    public void AddScore(int amount, int kill, int moneyReward)
    {
        score += amount;
        kills += kill;
        money += moneyReward;
        moneyText.text = money.ToString("0" + " $");
    }
    */
    /*
    private IEnumerator UpgradeWave()
    {
        waveNum++;
        kills = 0;
        reqKills = reqKills * 2;
        yield return new WaitForSeconds(5);
        waveText.text = "";
        StartCoroutine(SpawnEnemies());
    }
    */
    private IEnumerator SpawnEnemies()
    {
        for (int i = 1; i > 0; i++)
        {
            //Vector2 spawnPos = GameObject.Find("Player").transform.position;
            //spawnPos += Random.insideUnitCircle.normalized * spawnRadius;
            Vector2 spawnPos = spawnPoints[Random.Range(0, spawnPoints.Length)].position;
            Instantiate(enemies[Random.Range(0, enemies.Length)], spawnPos, Quaternion.identity);
            yield return new WaitForSeconds(1f);
        }
    }
}
