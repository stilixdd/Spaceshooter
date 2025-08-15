using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private float minSpeed;
    [SerializeField]
   private float maxSpeed;
   private float currentSpeed;
    // Start is called before the first frame update
    void Start()
    {
        SetPositionAndSpeed(); 
    }

    // Update is called once per frame
    void Update()
    {
        float amtToMove = currentSpeed * Time.deltaTime;
        transform.Translate(Vector3.down * amtToMove);

        if(transform.position.y <= -5)
        {
            SetPositionAndSpeed();
            Player.missed++;
            Player.UpdateStats();
        }
    }

    public void SetPositionAndSpeed()
    {
        currentSpeed = Random.Range(minSpeed, maxSpeed);
        float x = Random.Range(-6, +6);
        transform.position = new Vector3(x, 7.0f, 0);
    }

}
