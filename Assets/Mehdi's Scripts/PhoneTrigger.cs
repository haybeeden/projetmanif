using DG.Tweening;
using UnityEngine;


public class Righ : MonoBehaviour
{
    RectTransform phoneTransform;

    public GameObject imagePhone;

    public float enterTweenPosition;
    public float tweenDuration;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        phoneTransform = imagePhone.GetComponent<RectTransform>();
    }

    public void OnMouseEnter()
    {

        Debug.Log("Phone Enter");
        phoneTransform.DOMoveX(enterTweenPosition, tweenDuration)
           .SetEase(Ease.OutCirc);

        Debug.Log("Goodbye World");
        //imagePhone;
    }
}

