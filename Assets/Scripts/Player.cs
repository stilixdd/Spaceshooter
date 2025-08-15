using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public float projectileOffset;
    public float playerSpeed = 10.0f;
    public float rotateAngle = 20.0f;
    [SerializeField]
    public GameObject projectilePrefab;

   
    public GameObject playerExplosion;

    public static Text playerStats;
    public static int score = 0;

    public static int lives = 3;

    public static int missed = 0;

    // Start is called before the first frame update
    void Start()
    {
        playerStats = GameObject.Find("PlayerStats").GetComponent<Text>();
        UpdateStats();
    }

    public static void UpdateStats()
    {
        playerStats.text = "Score: " + score.ToString()
        + "\nLives: " + lives.ToString()
        + "\nMissed: " + missed.ToString();
    }
    // Update is called once per framew
    void Update()
    {
   
        float amtToMoveside = Input.GetAxis("Horizontal") * playerSpeed * Time.deltaTime;
        float amtToMove = Input.GetAxis("Vertical") * playerSpeed * Time.deltaTime;

        Vector3 newPosUp = transform.position + amtToMove * Vector3.up;

        if (newPosUp.y < 5.3f && newPosUp.y > -3.2f)
        {
            transform.position = newPosUp;
        }

        transform.Translate(Vector3.right * amtToMoveside, Space.World);
        transform.rotation = Quaternion.Euler(Vector3.down * Input.GetAxis("Horizontal") * rotateAngle);



        if (transform.position.x < -7.4f)
        {
            transform.position = new Vector3(7.4f, transform.position.y, transform.position.z);
        }
        if (transform.position.x > 7.4f)
        {
            transform.position = new Vector3(-7.4f, transform.position.y, transform.position.z);
        }


        if(Input.GetKeyDown("space"))
        {
            Vector3 position = new Vector3(transform.position.x,
transform.position.y + (0.6f * transform.localScale.y),
transform.position.z);
            // Fire projectile
            Instantiate(projectilePrefab, position, Quaternion.identity);


        }
        
    }

    void OnTriggerEnter(Collider other)
    {
        
        if (other.tag == "Enemy")
        {
            //tuka smenih
            lives--;
            UpdateStats();
            StartCoroutine(DestroyShip());



            Enemy enemy = other.gameObject.GetComponent<Enemy>();
            enemy.SetPositionAndSpeed();
        }
    }
    IEnumerator DestroyShip() {

        Instantiate(playerExplosion, transform.position, Quaternion.identity);
        gameObject.GetComponent<Renderer>().enabled = false;
        transform.position = new Vector3(0f, transform.position.y,
        transform.position.z);
        yield return new WaitForSeconds(1.5f);
        if (lives > 0)
            gameObject.GetComponent<Renderer>().enabled = true;
        else {
            SceneManager.LoadScene("Lose");
            
           

        }
            

    }

    public void ResetStats()
    {
        Player.score = 0;
        Player.lives = 3;
        Player.missed = 0;
    }
}
