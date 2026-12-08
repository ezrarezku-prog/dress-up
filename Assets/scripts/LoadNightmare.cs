using UnityEngine;
using System.Collections;
using sceneManagement = UnityEngine.SceneManagement;
public class LoadNightmare : MonoBehaviour

{
 public void LoadGame()
 {
     sceneManagement.SceneManager.LoadScene(2);
 }

}