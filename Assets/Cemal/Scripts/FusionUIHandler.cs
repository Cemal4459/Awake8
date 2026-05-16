using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FusionUIHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Referanslar")]
    public Image buttonImage; 
    public FusionManager fusionManager; 

    [Header("Görsel Durumlar (Sprites)")]
    public Sprite stateLocked;      
    public Sprite stateProximate;   
    public Sprite stateProximateHover; 
    public Sprite stateFused;       
    public Sprite stateFusedHover;  

    private bool isHovering = false; 
    private Button myButton; 

    void Awake()
    {
        myButton = GetComponent<Button>();
        if (myButton != null)
        {
            myButton.onClick.AddListener(OnButtonClicked);
            myButton.transition = Selectable.Transition.None;
        }
    }

 void Update()
{
    if (fusionManager == null || buttonImage == null) return;

    // 1. MEKANİK KONTROLÜ
    if (!fusionManager.canFuse)
    {
        // Mekanik kilitliyse resmi gizle ve tıklamayı kapat
        buttonImage.enabled = false;
        myButton.interactable = false;
        return; 
    }
    else
    {
        // Mekanik açıldıysa resmi göster
        if (!buttonImage.enabled)
        {
            buttonImage.enabled = true;
            myButton.interactable = true;
            Debug.Log("UI: Fusion Butonu artık GÖRÜNÜR ve TIKLANABİLİR!");
        }
    }

    UpdateVisuals();
}

    void UpdateVisuals()
    {
        if (fusionManager.isFused)
        {
            myButton.interactable = true; 
            buttonImage.sprite = isHovering ? stateFusedHover : stateFused;
        }
        else
        {
            float distance = Vector2.Distance(fusionManager.whitePlayer.transform.position, fusionManager.blackPlayer.transform.position);
            bool isCloseEnough = distance <= fusionManager.fusionDistance;

            if (!isCloseEnough)
            {
                myButton.interactable = false; 
                buttonImage.sprite = stateLocked;
                isHovering = false;
            }
            else
            {
                myButton.interactable = true; 
                buttonImage.sprite = isHovering ? stateProximateHover : stateProximate;
            }
        }
    }

    void OnButtonClicked()
    {
        if (fusionManager != null) fusionManager.ToggleFusion();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (myButton.interactable) isHovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
    }
}