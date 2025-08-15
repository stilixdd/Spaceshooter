using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Projectile : MonoBehaviour
{
    [SerializeField]
    public float projectileSpeed;

    public GameObject explosionPrefab;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float amtToMove = projectileSpeed * Time.deltaTime;
        transform.Translate(Vector3.up * amtToMove);
        if (transform.position.y > 6.4f)
        {
            Destroy(this.gameObject);
        }
    }
    void OnTriggerEnter(Collider other) 
    {
        if (other.tag == "Enemy")
        {
            Player.score += 100;
            Player.UpdateStats();
            if (Player.score >= 1000) {
                SceneManager.LoadScene("Win");
            }
            Enemy enemy = other.gameObject.GetComponent<Enemy>();
            Instantiate(explosionPrefab, transform.position, transform.rotation);
            enemy.SetPositionAndSpeed();
            Destroy(gameObject);


            

        }
    }
     

}
