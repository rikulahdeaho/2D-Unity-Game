using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerWeaponManager : MonoBehaviour
{
    [SerializeField] internal Player player;

    public Weapon currentWeapon;
    public GameObject CurWeapon;
    public GameObject FirWeapon;
    public GameObject SecWeapon;
    public Weapon fists;
    public GameObject Fists;
    public GameObject SpecialItem;

    public GameObject muzzleflash;
    public Transform testTarget;

    private bool canShoot = true;
    public bool reloading = false;
    public bool aiming = false;

    private float nextTimeToFire = 0;
    private float reloadCurTime = 0f;

    public int extraAmmo;
    public int ammo;
    public int Bullets;
    public int Rockets;

    private int activeSlot;
    public Transform Pipe;
    private Inventory inventory;

    public Text ammoTxt;
    public Text reloadTxt;

    private Animator anim;
    public BlowBack BB;
    public Transform attackPos;

    private void Start()
    {
        if (currentWeapon.type == "Gun")
            ammo = currentWeapon.magSize;

        Pipe = gameObject.transform.GetChild(1).GetChild(1).Find("Pipe").gameObject.transform;

        inventory = GetComponent<Inventory>();
        anim = GetComponent<Animator>();
        SetAnimOverlay();

        reloadTxt.text = "";
    }

    private void Update()
    {
        if (currentWeapon == null)
            currentWeapon = fists;


        if (Input.GetKeyDown(KeyCode.R) || ammo == 0 && currentWeapon.type != "Melee")
            StartReload();

        if (!canShoot)
        {
            reloadCurTime -= 1 * Time.deltaTime;
            reloadTxt.text = reloadCurTime.ToString("0.0");

            if (reloadCurTime <= 0f)
            {
                Reload();
                canShoot = true;
                reloadTxt.text = "";
                reloading = false;
            }
        }

        CheckAmmoTxt();
        Attacking();
        SetAnimOverlay();

        if (Input.GetKeyDown(KeyCode.Alpha1))
            SwitchWeapon(2);
        if (Input.GetKeyDown(KeyCode.Alpha2))
            SwitchWeapon(0);
        if (Input.GetKeyDown(KeyCode.Alpha3))
            SwitchWeapon(1);
    }

    private void Attacking()
    {
        if (!player.shopping)
        {
            if ((player.joysticksActive) ? player.joystickR.Vertical >= .5f || player.joystickR.Vertical <= -.5f || player.joystickR.Horizontal >= .5f || player.joystickR.Horizontal <= -.5f : Input.GetButton("Fire1"))
            {
                if (Time.time >= nextTimeToFire && canShoot == true)
                {
                    if (currentWeapon.type != "Melee")
                        ShakeManager.Instance.CamShake();

                    nextTimeToFire = Time.time + 1 / currentWeapon.fireRate;

                    if (currentWeapon.type == "Gun" && ammo > 0)
                    {
                        currentWeapon.Shoot(Pipe);
                        Instantiate(muzzleflash, Pipe.position, Quaternion.LookRotation(GameObject.Find("Dir").transform.position));
                        ammo--;
                        Bullets--;
                    }

                    if (currentWeapon.type == "Launcher" && ammo > 0)
                    {
                        currentWeapon.Shoot(Pipe);
                        Instantiate(muzzleflash, Pipe.position, Quaternion.LookRotation(GameObject.Find("Dir").transform.position));
                        ammo--;
                        Rockets--;
                    }

                    if (currentWeapon.type == "Test" && ammo > 0)
                    {
                        currentWeapon.TestShoot(Pipe);
                        BB = gameObject.transform.GetChild(1).GetChild(1).GetComponent<BlowBack>();
                        Instantiate(muzzleflash, Pipe.position, Quaternion.identity);
                        BB.BlowBackFunction();
                        ammo--;
                        Bullets--;
                    }

                    if (currentWeapon.type == "Shotgun" && ammo > 0)
                    {
                        currentWeapon.Shotgun(Pipe);
                        Instantiate(muzzleflash, Pipe.position, Quaternion.identity);
                        ammo--;
                        Bullets--;
                    }

                    anim.SetTrigger("Attack");
                }
            }
        }
    }

    private void CheckAmmoTxt()
    {
        if (currentWeapon.type != "Melee" && ammo == -1)
            ammoTxt.text = $"0/{extraAmmo}";
        else
            ammoTxt.text = $"{ammo}/{extraAmmo}";

        if (currentWeapon.type == "Melee")
        {
            ammoTxt.text = "";
        }
    }

    public void StartReload()
    {
        if (reloading == false)
        {
            if (ammo == 0)
                ammo = -1;

            reloading = true;
            canShoot = false;
            reloadCurTime = currentWeapon.reloadTime;
        }
        else
            CancelReload();
    }

    public void CancelReload()
    {
        reloading = false;
        canShoot = true;
        reloadTxt.text = "";
    }

    private void Reload()
    {
        int amount = currentWeapon.magSize - ammo;

        if (extraAmmo > amount)
        {
            extraAmmo = extraAmmo - amount;
            ammo = ammo + amount;
        }
        else
        {
            ammo = ammo + extraAmmo;
            extraAmmo = 0;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPos.position, currentWeapon.range);
    }

    private bool AnimatorIsPlaying()
    {
        //aiheuttaa pienen lagin aseita vaihtaessa
        return anim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1;
    }

    public void SwitchWeapon(int slot)
    {
        if (AnimatorIsPlaying() == false)
        {
            inventory.ChangeColorToDefault(activeSlot);
            activeSlot = slot;
            inventory.ChangeSlotColor(slot);

            if (slot == 0 && FirWeapon != null)
                WeaponActive(CurWeapon, FirWeapon, FirWeapon.GetComponent<InventoryPickUp>().weapon, 1);
            else if (slot == 1 && SecWeapon != null)
                WeaponActive(CurWeapon, SecWeapon, SecWeapon.GetComponent<InventoryPickUp>().weapon, 1);
            else
                WeaponActive(CurWeapon, Fists, fists, 1);
        }
    }

    private void WeaponActive(GameObject old, GameObject go, Weapon wp, int i)
    {
        if (reloading)
            CancelReload();

        old.GetComponent<InventoryPickUp>().curAmmo = ammo;
        old.transform.Find("Hand1").gameObject.SetActive(false);
        old.transform.Find("Hand2").gameObject.SetActive(false);

        //Jos on SwitchWeapon functiosta tuleva eikä käytetä jos tulee Drop Funtiosta
        if (i == 1)
        {
            old.transform.SetParent(gameObject.transform);
            old.SetActive(false);
        }

        CurWeapon = go;
        ammo = go.GetComponent<InventoryPickUp>().curAmmo;
        go.transform.rotation = CurWeapon.transform.rotation;
        go.SetActive(true);
        currentWeapon = wp;
        player.ChangeSpeed();
        CheckAmmoType();
        go.transform.Find("Hand1").gameObject.SetActive(true);
        go.transform.Find("Hand2").gameObject.SetActive(true);
        go.transform.SetParent(gameObject.transform.GetChild(1));
        go.transform.position = attackPos.transform.position;
        Pipe = gameObject.transform.GetChild(1).GetChild(1).Find("Pipe").gameObject.transform;
        SetAnimOverlay();
        anim.SetTrigger("Draw");
    }

    public void PickUpWeapon(Weapon wp, GameObject go)
    {
        if (!reloading)
        {
            if (CurWeapon != null)
            {
                if (FirWeapon == null || SecWeapon == null)
                {
                    go.transform.right = testTarget.position - transform.position;

                    go.transform.Find("Hand1").gameObject.SetActive(true);
                    go.transform.Find("Hand2").gameObject.SetActive(true);
                    go.transform.SetParent(gameObject.transform.Find("Weapon"));
                    go.transform.position = attackPos.transform.position;

                    inventory.ChangeColorToDefault(2);
                    inventory.ChangeColorToDefault(activeSlot);

                    CurWeapon.transform.SetParent(gameObject.transform);

                    if (FirWeapon == null)
                    {
                        FirWeapon = go;
                        activeSlot = 0;
                    }
                    else
                    {
                        SecWeapon = go;
                        activeSlot = 1;
                    }

                    inventory.ChangeSlotColor(activeSlot);
                    CurWeapon.SetActive(false);
                    currentWeapon = wp;
                    CurWeapon = go;
                    player.ChangeSpeed();
                    anim.SetTrigger("Draw");
                    CheckAmmoType();

                    Pipe = gameObject.transform.GetChild(1).GetChild(1).Find("Pipe").gameObject.transform;
                    if (go.GetComponent<InventoryPickUp>().curAmmo == 0)
                    {
                        ammo = wp.magSize;
                    }
                    else
                    {
                        ammo = go.GetComponent<InventoryPickUp>().curAmmo;
                    }
                }
            }
            else
            {
                CurWeapon = Fists;
                currentWeapon = fists;
            }
        }
    }

    public void DropWeapon(int slot)
    {
        if (reloading)
            CancelReload();

        Vector2 newPos = PrefabDropManager.Instance.Spawn(transform.position, null);
            
        if (slot == 0 && FirWeapon != null)
        {
            inventory.ChangeColorToDefault(0);
            FirWeapon.transform.position = newPos;
            FirWeapon.GetComponent<InventoryPickUp>().curAmmo = ammo;
            FirWeapon.transform.Find("Hand1").gameObject.SetActive(false);
            FirWeapon.transform.Find("Hand2").gameObject.SetActive(false);
            FirWeapon.SetActive(true);
            FirWeapon.transform.SetParent(null);

            if (FirWeapon.name == CurWeapon.name)
            {
                WeaponActive(CurWeapon, Fists, fists, 2);
                inventory.ChangeSlotColor(2);
            }
            FirWeapon = null;
        }
        else if (slot == 1 && SecWeapon != null)
        {
            inventory.ChangeColorToDefault(1);
            SecWeapon.transform.position = newPos;
            SecWeapon.GetComponent<InventoryPickUp>().curAmmo = ammo;
            SecWeapon.transform.Find("Hand1").gameObject.SetActive(false);
            SecWeapon.transform.Find("Hand2").gameObject.SetActive(false);
            SecWeapon.SetActive(true);
            SecWeapon.transform.SetParent(null);

            if (SecWeapon.name == CurWeapon.name)
            {
                WeaponActive(CurWeapon, Fists, fists, 2);
                inventory.ChangeSlotColor(2);
            }
            SecWeapon = null;
        }
    }

    private void CheckAmmoType()
    {
        if (currentWeapon.ammotype == Weapon.Ammotype.Bullet)
            extraAmmo = Bullets;
        else if (currentWeapon.ammotype == Weapon.Ammotype.Rocket)
            extraAmmo = Rockets;
    }

    private void SetAnimOverlay()
    {
        anim.runtimeAnimatorController = currentWeapon.animationsOverride;
    }
}
