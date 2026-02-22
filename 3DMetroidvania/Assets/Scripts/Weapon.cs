using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public Transform shotOrigin;
    public GameObject projectile;
    public float shotSpeed = 20f;

    private void Update()
    {
        if(Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    public void Shoot()
    {
        GameObject shot = Instantiate(projectile, shotOrigin.position, shotOrigin.rotation);

        Rigidbody rb = shot.GetComponent<Rigidbody>();
        if(rb != null )
        {
            rb.velocity = shotOrigin.forward * shotSpeed;
        }

        Destroy(shot, 5f);
    }
}
