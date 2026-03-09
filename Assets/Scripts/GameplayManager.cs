using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class Wave
{
    public GameObject[] enemies;
    public int enemiesCount;
    public float spawnRate;

    [Header("Enemies Left")]
    public int enemiesLeftToSpawnMore;
    public float enemiesLeftSpawnRate;
    public int count;
}

public class GameplayManager : MonoBehaviour
{
    public static GameplayManager instance;

    public int money;

    private int score;
    private int kills;
    private int waveNum = 0;

    public int reqKills = 0;

    public bool roundEnded = false;

    [SerializeField]
    private float minSpawnRadius = 40f;
    [SerializeField]
    private float maxSpawnRadius = 60f;

    public Wave[] wave;

    [SerializeField]
    private Transform[] spawnPoints;
    public Text moneyText;
    [SerializeField]
    private Text waveText;
    [SerializeField]
    private Text KillsLeftText;

    public GameObject[] shops;

    [SerializeField]
    private int enemyNum;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        moneyText.text = money.ToString("0" + " $");
        StartCoroutine(SpawnEnemies(wave[waveNum].enemiesCount));
        waveNum = 0;
        reqKills = wave[waveNum].enemiesCount;
        roundEnded = false;

        //Tarkistaa Enemyt 3 sekunnin välein
        InvokeRepeating("GetEnemiesCount", 2f, 3f);
        //InvokeRepeating("CheckEnemies", 2f, wave[waveNum].enemiesLeftSpawnRate);
    }

    private void Update()
    {
        if (kills >= reqKills)
        {
            int i = waveNum + 1;
            waveText.text = i + " Wave Completed";
            roundEnded = true;
            StartCoroutine(UpgradeWave());
        }
    }

    public void AddScore(int amount, int kill, int moneyReward)
    {
        score += amount;
        kills += kill;
        money += moneyReward;
        moneyText.text = money.ToString("$ " +"0");
    }

    private IEnumerator UpgradeWave()
    {
        waveNum++;
        kills = 0;
        reqKills = wave[waveNum].enemiesCount;
        yield return new WaitForSeconds(10);
        waveText.text = "";
        StartCoroutine(SpawnEnemies(wave[waveNum].enemiesCount));
        roundEnded = false;
    }

    private void GetEnemiesCount()
    {
        //CPU SYÖPPÖ
        enemyNum = GameObject.FindGameObjectsWithTag("Enemy").Length;
    }

    private void CheckEnemies()
    {
        if (enemyNum < wave[waveNum].enemiesLeftToSpawnMore && !roundEnded)
        {
            StartCoroutine(SpawnMoreEnemies());
        }
    }

    private IEnumerator SpawnMoreEnemies()
    {
        print("SpawnMoreEnemies()");
        for (int i = 0; i < wave[waveNum].enemiesCount; i++)
        {
            Vector2 playerPos = GameObject.Find("Player").transform.position;
            GameObject[] spawnPoints = GameObject.FindGameObjectsWithTag("SpawnPoint");
            List<Vector2> correctSpawnPoints = new List<Vector2>();

            foreach (GameObject spawn in spawnPoints)
            {
                if (spawn != null)
                {
                    float currentDistance = Vector2.Distance(playerPos, spawn.transform.position);
                    if (currentDistance < maxSpawnRadius && currentDistance > minSpawnRadius)
                        correctSpawnPoints.Add(spawn.transform.position);
                }
            }

            Instantiate(wave[waveNum].enemies[Random.Range(0, wave[waveNum].enemies.Length)], correctSpawnPoints[Random.Range(0, correctSpawnPoints.Count)], Quaternion.identity);
            reqKills++;
            yield return new WaitForSeconds(wave[waveNum].enemiesLeftSpawnRate);
        }
    }

    private IEnumerator SpawnEnemies(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector2 playerPos = GameObject.Find("Player").transform.position;
            GameObject[] spawnPoints = GameObject.FindGameObjectsWithTag("SpawnPoint");
            List<Vector2> correctSpawnPoints = new List<Vector2>();

            foreach (GameObject spawn in spawnPoints)
            {
                if (spawn != null)
                {
                    float currentDistance = Vector2.Distance(playerPos, spawn.transform.position);
                    if (currentDistance < maxSpawnRadius && currentDistance > minSpawnRadius) 
                        correctSpawnPoints.Add(spawn.transform.position);
                }
            }

            Instantiate(wave[waveNum].enemies[Random.Range(0, wave[waveNum].enemies.Length)], correctSpawnPoints[Random.Range(0, correctSpawnPoints.Count)], Quaternion.identity);
            yield return new WaitForSeconds(wave[waveNum].spawnRate);
        }
    }

    private void SpawnShopBoxes()
    {
        List<GameObject> points = new List<GameObject>();
        points.AddRange(GameObject.FindGameObjectsWithTag("ShopPoint"));

        for (int a = 0; a < 2; a++)
        {
            for (int i = 0; i < shops.Length; i++)
            {
                GameObject asd = points[Random.Range(0, points.Count)];
                Instantiate(shops[i].gameObject, asd.transform.position, Quaternion.identity);
                points.Remove(asd);
            }
        }
    }

}
