using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Point3 : MonoBehaviour
{
    public GameObject jumpKey;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            PlayerTutorial player = collision.GetComponent<PlayerTutorial>();
            jumpKey.SetActive(false);
            
            
        }
    }
}
