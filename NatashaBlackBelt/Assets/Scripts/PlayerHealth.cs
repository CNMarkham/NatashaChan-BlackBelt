using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int MaxPlayerHealth = 100;
    public int CurrentaPlayerHealth;
    public int Enemydamage = 25;
    public GameObject Player;
    public float speed = 15f;
    // Start is called before the first frame update
    void Start()
    {
      //  CurrentaPlayerHealth = 100;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //void OnCollisionEnter(Collision collision)
  //  {
     //   if (collision.gameObject.CompareTag("Enemy"))
      //  {
      //      TakeDamage(25);
      //      speed -= 10;
      //  }
  //  }
   // public void TakeDamage(int damage)
   // {
    //    CurrentaPlayerHealth -= damage;
    //    Debug.Log("Player Health: " + CurrentaPlayerHealth);

     //   if (CurrentaPlayerHealth <= 0)
     //   {
      //      Destroy(Player);
      //      SceneManager.LoadScene(4);
      //  }
   // }
}
