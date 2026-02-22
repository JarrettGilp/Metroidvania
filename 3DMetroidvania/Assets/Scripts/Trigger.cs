using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Trigger : MonoBehaviour
{
    public UnityEvent onTriggerEnter, onTriggerExit;

    public void OnTriggerEnter(Collider other)
    {
        onTriggerEnter?.Invoke();
    }

    public void OnTriggerExit(Collider other) 
    {
        onTriggerExit?.Invoke(); 
    }

}
