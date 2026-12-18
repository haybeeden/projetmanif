using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEngine.RuleTile.TilingRuleOutput;




public class PhoneManager : MonoBehaviour
{
    RectTransform exitPhone;

    public Vector2 exitTweenPosition;
    public float tweenDuration;

    public GameObject messagePhone;
    public GameObject naomi2Button;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        exitPhone = GetComponent<RectTransform>();

        messagePhone.SetActive(false);
        naomi2Button.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ExitPhone()
    {
        exitPhone.DOAnchorPos(exitTweenPosition, tweenDuration)
            .SetEase(Ease.OutExpo);
    }

    public void ChangeMessage(RectTransform targetMessage) // changer de page sur le site
    {
        targetMessage.SetAsLastSibling();
    }

    /* public void OnPointerExit()
     {
         Debug.Log("BBL");
         transform.DOMoveX(exitTweenPosition, tweenDuration)
            .SetEase(Ease.OutExpo);
         Invoke("AbleTrigger", tweenDuration);
     }

     public void AbleTrigger()
     {
         phoneTrigger.SetActive(true);
     }*/
}