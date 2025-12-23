using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Weapon Power")]
    public int weaponPower = 1;
    public int maxWeaponPower = 4;

    private GunFire gunFire;

    void Awake()
    {
        gunFire = GetComponent<GunFire>();
    }

    public void IncreasePower()
    {
        weaponPower++;

        if (weaponPower > maxWeaponPower)
            weaponPower = maxWeaponPower;

        gunFire.SetWeaponPower(weaponPower);

        Debug.Log("Weapon Power = " + weaponPower);
    }

    public void DecreasePower()
    {
        weaponPower--;

        if (weaponPower < 1)
            weaponPower = 1;

        gunFire.SetWeaponPower(weaponPower);
    }
}
