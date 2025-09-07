using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Menu : MonoBehaviour
{
    public static bool GameStarted = false;
    public void PlayGame()
    {
        Debug.Log("ana aho");
        GameStarted = true; // resume game
        SceneManager.LoadSceneAsync(1);
    }
    public static void EndGame()
    {
        GameStarted = false;
        SceneManager.LoadSceneAsync(0);

    }

}
