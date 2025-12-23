using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunFire : MonoBehaviour
{
    [Header("Fire Points")]
    public Transform leftGun;
    public Transform centerGun;
    public Transform rightGun;

    [Header("Bullet Prefabs")]
    public GameObject normalBullet;
    public GameObject laserBullet;
    public GameObject spreadBullet;
    public float fireRate = 0.15f;

    private PlayerInputActions inputActions;
    private float nextFireTime;

    private int weaponPower = 1;

    public void SetWeaponPower(int power)
    {
        weaponPower = power;
    }

    public void Fire()
    {
        switch (weaponPower)
        {
            case 1:
                FireSingle();
                break;

            case 2:
                FireDouble();
                break;

            case 3:
                FireTriple();
                break;

            case 4:
                FireLaser();
                break;
        }
    }

    void FireSingle()
    {
        if (Time.time < nextFireTime) return;

        nextFireTime = Time.time + fireRate;
        Instantiate(normalBullet, centerGun.position, Quaternion.identity);
    }

    void FireDouble()
    {
        if (Time.time < nextFireTime) return;

        nextFireTime = Time.time + fireRate;
        Instantiate(normalBullet, leftGun.position, Quaternion.identity);
        Instantiate(normalBullet, rightGun.position, Quaternion.identity);
    }

    void FireTriple()
    {
        if (Time.time < nextFireTime) return;

        nextFireTime = Time.time + fireRate;
        Instantiate(normalBullet, leftGun.position, Quaternion.identity);
        Instantiate(normalBullet, centerGun.position, Quaternion.identity);
        Instantiate(normalBullet, rightGun.position, Quaternion.identity);
    }

    void FireLaser()
    {
        if (Time.time < nextFireTime) return;

        nextFireTime = Time.time + fireRate;
        Instantiate(laserBullet, centerGun.position, Quaternion.identity);
    }

    void Awake()
    {
        inputActions = new PlayerInputActions();
        inputActions.Player.Enable();

        inputActions.Player.Fire.performed += _ => Fire();
    }

    void OnDestroy()
    {
        inputActions.Player.Fire.performed -= _ => Fire();
        inputActions.Player.Disable();
    }
}
