using DG.Tweening;
using UnityEngine;

public class ImageManager : MonoBehaviour
{

    public GameObject phoneTrigger;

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

    public void OnMouseExit()
    {
        Debug.Log("BBL");
        transform.DOMoveX(exitTweenPosition, tweenDuration)
           .SetEase(Ease.OutExpo);
        Invoke("AbleTrigger", tweenDuration);
    }

    public void AbleTrigger()
    {
        phoneTrigger.SetActive(true);
    }
}
