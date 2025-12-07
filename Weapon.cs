using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    

    [Header("Shooting")]
    [SerializeField] private bool isShooting;
    public bool readyToShoot;
    private bool allowReset = true;
    public float shootingDelay = 2f;

    [Header("Burst Settings")]
    public int bulletsPerBrust = 3;
    public int burstBulletsLeft;
    public float spreadIntensity;

    [Header("Bullet Settings")]
    public GameObject bulletPrefab;
    public Transform bulletSpawn;
    public float bulletVelocity = 30;
    public float bulletPrefabLifeTime = 3f;

    [Header("Muzzle Effect Settings")]
    public GameObject muzzleEffect;

    [Header("Reloading Settings")]
    public float reloadTime;
    public int magazineSize;
    public int bulletsLeft;

    public Vector3 spawnPosition;
    public Vector3 spawnRotation;
    public bool isReloading;
    public bool isActiveWeapon;

    [Header("Sounds")]
    public AudioClip ShootingSound;
    public AudioClip ReloadingSound;

    
    internal Animator anim;

    public enum WeaponModel
    {
        Pistol,
        Rifle
    }
    public WeaponModel curentWeaponModel;
    public enum ShootingMode
    {
        Single,
        Burst,
        Auto
    }

    public ShootingMode currentShootingMode;


    private void Awake()
    {
        readyToShoot = true;
        burstBulletsLeft = bulletsPerBrust;
        anim = GetComponent<Animator>();

        bulletsLeft = magazineSize;
    }
    void Update()
    {
        if (isActiveWeapon)
        {

            if(Input.GetMouseButtonDown(1))
            {
                anim.SetTrigger("enterADS");
            }
            if (Input.GetMouseButtonUp(1))
            {
                anim.SetTrigger("exitADS");
            }



            if (currentShootingMode == ShootingMode.Auto)
            {
                isShooting = Input.GetKey(KeyCode.Mouse0);
            }
            else if (currentShootingMode == ShootingMode.Single || currentShootingMode == ShootingMode.Burst)
            {
                isShooting = Input.GetKeyDown(KeyCode.Mouse0);
            }

            // reload
            if (Input.GetKeyDown(KeyCode.R) && bulletsLeft < magazineSize && isReloading == false && WeaponManager.Instance.CheckAmountLeftFor(curentWeaponModel) >0)
            {
                Reload();
            }

            // Auto reload when mag empty
            if (readyToShoot && isShooting == false && isReloading == false && bulletsLeft <= 0)
            {
                Reload();
            }

            if (readyToShoot && isShooting && bulletsLeft > 0)
            {
                burstBulletsLeft = bulletsPerBrust;
                FireWeapon();
            }

            
        }

    }

    

    private void FireWeapon()
    {
        bulletsLeft--;

        muzzleEffect.GetComponent<ParticleSystem>().Play();

        anim.SetTrigger("RECOIL");

        SoundManager.Instance.PlayShootingSound(curentWeaponModel);

        readyToShoot = false;
        Vector3 shootingDirection = CalculateDirectionAndSpread().normalized;



        GameObject bullet = Instantiate(bulletPrefab, bulletSpawn.position, Quaternion.identity);

        // Pointing the bullet to face shooting direction
        bullet.transform.forward = shootingDirection;
        // Shoot the bullet
        bullet.GetComponent<Rigidbody>().AddForce(bulletSpawn.forward.normalized * bulletVelocity, ForceMode.Impulse);
        // Destroy Bullet after lifetime
        StartCoroutine(DestroyBulletAfterTime(bullet,bulletPrefabLifeTime));


        //Check if we are done shooting
        if (allowReset)
        {
            Invoke("ResetShot", shootingDelay);
            allowReset = false;
        }

        // Burst Mode
        if (currentShootingMode == ShootingMode.Burst && burstBulletsLeft >1)
        {
            burstBulletsLeft--;
            Invoke("FireWeapon", shootingDelay);
        }
    }

    private void Reload()
    {
        SoundManager.Instance.PlayReloadSound(curentWeaponModel);

        anim.SetTrigger("RELOAD");
        isReloading = true;

        Invoke("ReloadCompleted", reloadTime);

    }

    private void ReloadCompleted()
    {
        if (WeaponManager.Instance.CheckAmountLeftFor(curentWeaponModel) > magazineSize)
        {
            bulletsLeft = magazineSize;
            WeaponManager.Instance.DecreaseTotalAmmo(bulletsLeft, curentWeaponModel);

        }
        else
        {
            bulletsLeft = WeaponManager.Instance.CheckAmountLeftFor(curentWeaponModel);
            WeaponManager.Instance.DecreaseTotalAmmo(bulletsLeft, curentWeaponModel);
        }


            isReloading = false; 
    }


    private void ResetShot()
    {
        readyToShoot = true;
        allowReset = true;
    }

    public Vector3 CalculateDirectionAndSpread()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        Vector3 targetPoint;
        if(Physics.Raycast(ray, out hit))
        {
            targetPoint = hit.point;
        }
        else
        {
            // Shooting in the air
            targetPoint = ray.GetPoint(100);
        }
        Vector3 direction = targetPoint - bulletSpawn.position;

        float x = UnityEngine.Random.Range(-spreadIntensity, spreadIntensity);
        float y = UnityEngine.Random.Range(-spreadIntensity, spreadIntensity);

        // Returning the direction and spread
        return direction + new Vector3(x, y, 0);
    }


    private IEnumerator DestroyBulletAfterTime(GameObject bullet, float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(bullet);
    }
}
