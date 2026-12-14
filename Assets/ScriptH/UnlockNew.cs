using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UnlockNew : MonoBehaviour
{
   public List<GameObject> elementsToUnlock;
   public TMP_InputField passwordInputField;
   public string correctPassword = "1234"; //à changer pour le code final
    void Start()
    {
        foreach(GameObject lockedElement in elementsToUnlock)
        {
            lockedElement.SetActive(false);
        }
    }

    public void ClickToUnlock(GameObject targetElement) // ptdr si 1 élément unlock plusieurs trucs, juste dupliquer le OnClick() (oui bon voilà oh hein)
    {
        targetElement.SetActive(true);
        // play sound
        // voir pour peut etre avoir des tags différents sur les targetElements et jouer tel ou tel son pour la notification ?
        // faudrait au moins réussir à faire la différence entre page unlocked et note unlocked...
    }

    public void ClickToReplace(radioDialogueManager radioManager)
    {
        radioManager.NextShow();
    }

    public void ClickToVerify(GameObject targetElement)
    {
        if (passwordInputField.text == correctPassword)
        {
        targetElement.SetActive(true);
        //playsound (correct)
        //potentiellement set active false la page du mdp
        }
        else{
        //playsound (false)
        passwordInputField.text = "";
        }
    }
}
