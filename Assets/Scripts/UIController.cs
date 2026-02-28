using UnityEngine;

public class UIController : MonoBehaviour
{
    [SerializeField] private GameObject infoPanel;

    // Кнопка «Информация» вызывает этот метод
    public void ToggleInfo()
    {
        if (infoPanel != null)
            infoPanel.SetActive(!infoPanel.activeSelf);
    }
}