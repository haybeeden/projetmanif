using System.Collections.Generic;
using UnityEngine;

public class UnlockNew : MonoBehaviour
{
   public List<GameObject> elementsToUnlock;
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
        // voir pour peut etre avoir des tags différents sur les targetElements et jouer tel ou tel son pour la notification
    }

    public void ClickToReplace()
    {
        /// notamment pour lignes de Radio
    }

    public void ClickToVerify(GameObject targetElement)
    {
        /// il faudra vérifier une liste probablement de string pour ensuite faire :
        /// targetElement.SetActive(true);
    }
}
