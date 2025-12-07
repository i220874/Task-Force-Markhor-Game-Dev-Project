using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Weapon;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; set; }

    public AudioSource SoundPlay;
    public AudioClip ShootingPistolSound;
    public AudioClip ReloadingPistolSound;

    public AudioClip ShootingRifleSound;
    public AudioClip ReloadingRifleSound;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void PlaySound(AudioClip sound)
    {
        SoundPlay.PlayOneShot(sound);   
    }

    public void PlayShootingSound(WeaponModel weapon)
    {
        switch (weapon)
        {
            case WeaponModel.Pistol:
                SoundPlay.PlayOneShot(ShootingPistolSound);
                break;
            case WeaponModel.Rifle:
                SoundPlay.PlayOneShot(ShootingRifleSound);
                break;
        }

    }

    public void PlayReloadSound(WeaponModel weapon)
    {
        switch (weapon)
        {
            case WeaponModel.Pistol:
                SoundPlay.PlayOneShot(ReloadingPistolSound);
                break;
            case WeaponModel.Rifle:
                SoundPlay.PlayOneShot(ReloadingRifleSound);
                break;
        }

    }

}
