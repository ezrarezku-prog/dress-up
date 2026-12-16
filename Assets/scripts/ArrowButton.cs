using UnityEngine;

public class ArrowButton : MonoBehaviour
{
   public GameObject [] tops;
   private int currentIndex = 0;

   public void ShowNext()
    {
        if (tops.Length == 0) return;

        currentIndex = (currentIndex + 1) % tops.Length;
        UpdateActiveTop();
    }
    
    public void ShowPrevious()
    {
        if (tops.Length == 0) return;
        if (currentIndex <= 0)
        currentIndex = tops.Length - 1;
        else currentIndex--;
        UpdateActiveTop();
    }
    private void UpdateActiveTop()
    {
    for (int i = 0; i < tops.Length; i++)
        {
           tops[i].SetActive(i == currentIndex);
        
        }
    }


}
