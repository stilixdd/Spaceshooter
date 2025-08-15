using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonBehaviour : MonoBehaviour
{
    public void LoadLevelByName(string levelName)
    {
        
        SceneManager.LoadScene(levelName);
        
        
    }

    public void Update()
    {
        if (Input.anyKeyDown) {
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex +1);

           

        }

         void QuitGame()
        {
            if(Input.GetKey(KeyCode.Escape))
            Application.Quit();
        }

        void StartOver(string MainMenu)
        {
            if (Input.anyKeyDown) { 
            SceneManager.LoadScene(MainMenu);
        }
        }

    }
}
