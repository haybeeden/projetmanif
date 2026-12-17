using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEngine.RuleTile.TilingRuleOutput;




public class PhoneManager : MonoBehaviour
{

    public float exitTweenPosition;
    public float tweenDuration;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ExitPhone()
    {
        GetComponent<RectTransform>().DOMoveX(exitTweenPosition, tweenDuration)
            .SetEase(Ease.OutExpo);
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