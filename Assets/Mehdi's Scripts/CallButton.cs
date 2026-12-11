using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.UIElements;

public class CallButton : MonoBehaviour
{
    public GameObject imageCall;
    public GameObject imageMessage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        imageMessage.GetComponent<UIDocument>().rootVisualElement.visible = false;
        imageCall.GetComponent<UIDocument>().rootVisualElement.visible = true; 
    }

    // Update is called once per frame
    void Update()
    {
        
    }


}
