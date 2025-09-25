using System  Colections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon: MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform bulletSpawn;
    public float bulletVelocity = 30;
    public float bulletPrefablifetime = 3f;

    void Update()
    {
        //Clicl Izquierdo del Mause
        if (Input.GetKeyDown(KeyCode.Mause0))
        {
            FireWeapon();
        }
    }

    private void FireWeapon()
    {
        //Instanciar la Bala
        GameObject bullet = Instantiate(bulletPrefab, bulletSpawn.position, Quaternion.identity);
        //Dispara la Bala
        bullet.GetComponent<Rigidbody>().AddFource (bulletSpawn.forward.normalized * bulletVelocity,ForceMode.Impulse);
        // Destruir la Bala despues de un tiempo
        StartCoroutine(DestroyBulletAfterTime(bullet, bulletPrefablifetime)); 
    }

    private IEnumerator DestroyBulletAfterTime(GameObject bullet, float bulletPrefablifetime)
    {
        yield return new WaitForSeconds(delay);
        Destroy(bullet);
    }
}