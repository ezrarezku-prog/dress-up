using UnityEngine;
using System.Collections;
using sceneManagement = UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
 public void LoadGame()
 {
     sceneManagement.SceneManager.LoadScene(1);
 }

}
