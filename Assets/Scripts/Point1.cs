using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Point1 : MonoBehaviour
{
    public GameObject AKey;
    public GameObject DKey;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            PlayerTutorial player = collision.GetComponent<PlayerTutorial>();
            AKey.SetActive(false);
            DKey.SetActive(false);

            
            
        }
    }
}
