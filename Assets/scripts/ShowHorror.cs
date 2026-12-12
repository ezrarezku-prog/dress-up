using UnityEngine;
using System;

public class ShowHorror : MonoBehaviour
{
    [SerializeField] private GameObject normalVisual;
    [SerializeField] private GameObject horrorVisual;

    public static bool HorrorOn { get; private set;}
    private static event Action<bool> OnVisualChanged;

    private void OnEnable()
    {
        OnVisualChanged += ApplyHorrorVisual;
        ApplyHorrorVisual(HorrorOn);
        
    }

    private void OnDisable()
    {
        OnVisualChanged -= ApplyHorrorVisual;
    }

    private void ApplyHorrorVisual(bool showHorror)
    { 
        if (normalVisual != null) normalVisual.SetActive(!showHorror);
        if (horrorVisual != null) horrorVisual.SetActive(showHorror);
    }

    public static void SetHorrorVisual(bool showHorror)
    {
        HorrorOn = showHorror;
        OnVisualChanged?.Invoke(HorrorOn);
    }

    public static void ToggleHorrorVisual()
    {
        SetHorrorVisual(!HorrorOn);
    }


}
