using DG.Tweening;
using UnityEngine;


public class Righ : MonoBehaviour
{

    bool mouseEnter = false;

    public GameObject imagePhone;

    public float enterTweenPosition;
    public float exitTweenPosition;
    public float tweenDuration;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RectTransform phoneTransform = imagePhone.GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        if (mouseEnter == true)
        {
            /*imagePhone*.PhoneEnter();*/
            mouseEnter = false;
        }

    }

    public void OnMouseEnter()
    {
<<<<<<< HEAD
        Debug.Log("Phone Enter");
        /*phoneTransform*/
        imagePhone.GetComponent<RectTransform>().DOMoveX(enterTweenPosition, tweenDuration)
           .SetEase(Ease.OutCirc);
=======
        Debug.Log("Goodbye World");
        //imagePhone;
>>>>>>> c76d9c7031488ef0f40f5b18baea16adb875c38a
    }
}

