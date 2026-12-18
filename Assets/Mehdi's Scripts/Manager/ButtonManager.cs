using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.UIElements;

public class ButtonManager : MonoBehaviour
{
    /* OBSOLETE FOR ARCHIVE*/
    public Button callButton;
    public Button messageButton;

    private UIDocument uiCall;
    private UIDocument uiMessage;

    public GameObject imageCall;
    public GameObject imageMessage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        uiMessage = imageMessage.GetComponent<UIDocument>();
        uiCall = imageCall.GetComponent<UIDocument>();

        /*callButton.clicked.AddListener(CallScreen);*/

        /* pourquoi le onClick/clicked.AddListener ne marche pas is beyond me, j'en ai marre, putain de Unity 6000*/
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Test()
    {
        Debug.Log("test");

    }

    public void ToggleVisibility(GameObject imageCall, bool includeDescendants)
    {

    }
    public void CallScreen()
    {
        uiMessage.rootVisualElement.visible = false;
        uiCall.rootVisualElement.visible = true;
        Debug.Log("button work");
        /*callButton.onClick.RemoveListener(CallScreen);
        messageButton.onClick.AddListener(MessageScreen);*/

    }

    public void MessageScreen()
    {
        uiCall.rootVisualElement.visible = false;
        uiMessage.rootVisualElement.visible = true;
        Debug.Log("button message work");
        /*messageButton.onClick.RemoveListener(MessageScreen);
        callButton.onClick.AddListener(CallScreen);*/
    }
}
