using System;
using UnityEngine;

public class Apple : MonoBehaviour
{
    public event Action OnEat;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {

            Destroy(gameObject);         
        }      
        else
        {
            Debug.Log(collision.gameObject.tag);
        }
    }
}
