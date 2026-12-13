using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMove : MonoBehaviour
{
    public float speedx = 40f;
    public float speedy = 40f;
    public float  mouseSens = 100f;
    public float yaw;
    public float pitch;
    public int MaxPlayerHealth = 100;
    public int CurrentaPlayerHealth;
    public int Enemydamage = 25;
    public GameObject BloodSpatter;
    public GameObject Player;
    Rigidbody rb;
    public GameObject viewCamera;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        rb.AddForce(transform.forward * vertical * speedy);
        rb.AddForce(transform.right * horizontal * speedx);
        

        float mouseX = Input.GetAxis("Mouse X") * mouseSens * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSens * Time.deltaTime;
     
        yaw += mouseX;
        pitch += mouseY * -1;
        viewCamera.transform.localEulerAngles = new Vector3(pitch, 0, 0);
        transform.eulerAngles = new Vector3(0, yaw);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(25);
            //Instantiate(BloodSpatter, new Vector3(-324, 8, 0), Quaternion.identity);
            speedy -= 9;
            speedx -= 9;
        }
    }
    public void TakeDamage(int damage)
    {
        CurrentaPlayerHealth -= damage;
        Debug.Log("Player Health: " + CurrentaPlayerHealth);

        if (CurrentaPlayerHealth <= 0 || speedy <= 0)
        {
            Destroy(Player);
            SceneManager.LoadScene(4);
        }
    }

}
