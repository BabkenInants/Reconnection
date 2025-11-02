using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButton : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private AudioClip hoverSound;
    public void OnPointerEnter(PointerEventData eventData) =>
    AudioManager.Instance.PlaySFX(hoverSound);
}
