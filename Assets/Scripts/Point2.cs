using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Point2 : MonoBehaviour
{
    public GameObject healt;
    public GameObject stamina;
    public GameObject jumpKey;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            PlayerTutorial player = collision.GetComponent<PlayerTutorial>();
            healt.SetActive(true);
            stamina.SetActive(true);
            player.canJump=true;
            jumpKey.SetActive(true);
            
        }
    }
}
