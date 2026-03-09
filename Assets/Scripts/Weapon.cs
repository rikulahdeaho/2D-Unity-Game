using UnityEngine;

[CreateAssetMenu(fileName="New Weapon", menuName = "WeaponBlueprint")]
public class Weapon : ScriptableObject
{
    public Sprite curWeaponSpr;

    public GameObject bulletPrefab;
    public float fireRate = 1;
    public int damage = 20;
    public float range;
    public int magSize;
    public int spread;
    public string type;
    public GameObject prefab;
    public float speed;
    public float reloadTime = 3f;
    public float speedReduction;
    public enum Ammotype { Bullet, Rocket }
    public Ammotype ammotype;

    //weapon animations override
    public AnimatorOverrideController animationsOverride;

    public AnimatorOverrideController GetOverride()
    {
        return animationsOverride;
    }

    public void Shoot(Transform pipe)
    {
        Instantiate(bulletPrefab, pipe.transform.position, pipe.rotation);
    }

    public void Shotgun(Transform pipe)
    {
        int a = Random.Range(10, 25);
        for (int i = 0; i < a; i++)
        {
            Instantiate(bulletPrefab, GameObject.Find("Firepoint").transform.position, pipe.rotation);
        }
    }

    public void TestShoot(Transform pipe)
    {
        Instantiate(bulletPrefab, GameObject.Find("Firepoint").transform.position, pipe.rotation);
        //BB = prefab.GetComponent<BlowBack>();
        //BB.BlowBackFunction();
    }
}
