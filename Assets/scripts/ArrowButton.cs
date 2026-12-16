using UnityEngine;

public class ArrowButton : MonoBehaviour
{
   public GameObject [] tops;
   private int currentIndex = 0;

   public void ShowNext()
    {
        if (tops.Length == 0) return;

        currentIndex = (currentIndex + 1) % tops.Length;
    
    for (int i = 0; i < tops.Length; i++)
        {
           tops[i].SetActive(i == currentIndex);
        
        }
    }


}
