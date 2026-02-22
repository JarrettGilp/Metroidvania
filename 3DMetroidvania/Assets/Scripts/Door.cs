using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    public Animator doorAnimator;
    private MeshRenderer doorMeshRenderer;

    public Material normalDoorMat, shotDoorMat;
    public AmmoType requiredAmmoType;
    public bool isAccessible = true;
    public bool isOpen = false;

    private void Start()
    {
        doorMeshRenderer = GetComponent<MeshRenderer>();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (!isAccessible || isOpen) return;

        Projectile projectile = other.GetComponent<Projectile>();
        if (projectile == null) return;

        if( projectile.ammoType == requiredAmmoType )
        {
            doorMeshRenderer.material = shotDoorMat;
            OpenDoor();
        }
    }

    public void OpenDoor()
    {
        doorAnimator.SetBool("character_nearby", true);
        isOpen = true;
        StartCoroutine(DoorTimer());
    }

    public IEnumerator DoorTimer()
    {
        yield return new WaitForSeconds(5f);
        doorAnimator.SetBool("character_nearby", false);
        doorMeshRenderer.material = normalDoorMat;
        isOpen = false;
    }
}
