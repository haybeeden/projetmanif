using DG.Tweening;
using UnityEngine;


public class Righ : MonoBehaviour
{
    RectTransform phoneTransform;

    public GameObject imagePhone;

    public Vector2 enterTweenPosition;
    public float tweenDuration;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        phoneTransform = imagePhone.GetComponent<RectTransform>();
    }

    public void OnMouseEnter()
    {

        Debug.Log("Phone Enter");
        phoneTransform.DOAnchorPos(enterTweenPosition, tweenDuration)
           .SetEase(Ease.OutCirc);

        Debug.Log("Goodbye World");
        //imagePhone;
    }
}

