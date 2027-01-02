using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHoverIndicator : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject indicator;

    void Awake()
    {
        indicator.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        indicator.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        indicator.SetActive(false);
    }
}