using UnityEngine;
using sceneManagement = UnityEngine.SceneManagement;

public class LoadSample : MonoBehaviour
{
   public void LoadGame()
 {
     sceneManagement.SceneManager.LoadScene(1);
 }
}
