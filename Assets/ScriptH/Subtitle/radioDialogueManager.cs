using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System.Collections;

public class radioDialogueManager : MonoBehaviour
{
    public List<radioSpeechEntry> radioShowEntries = new();
    public TextMeshProUGUI radioSubUI;

    int currentShowIndex = 0;
    Coroutine currentRoutine;

    void Start()
    {
        PlayShow(0); //premiere emission de radio
    }

    public void PlayShow(int index)
    {
        if (index < 0 || index >= radioShowEntries.Count) return;

        if (currentRoutine != null) StopCoroutine(currentRoutine);

        currentShowIndex = index;
        currentRoutine = StartCoroutine(PlayShowRoutine(radioShowEntries[index]));
    }

    IEnumerator PlayShowRoutine(radioSpeechEntry show)
    {
        Restart:
        foreach(var line in show.radioShow)
        {
            //Debug.Log("Tentative de passer un dialogue");
            if(line.lineTxt != "")
            {
                if(line.lineTime != 0)
                {
                    //Debug.Log("Dialogue correct");
                    radioSubUI.text = line.lineTxt;
                    yield return new WaitForSeconds(line.lineTime); // attends lineTime secondes avant de passer à la prochaine ligne
                    }
                }
            else goto Restart;
        }
    }

    public void NextShow()
    {
        if (currentShowIndex + 1 >= radioShowEntries.Count)
        {
            Debug.Log("No more Shows");
        }
        PlayShow(currentShowIndex + 1);
    }
}

// using UnityEngine;
// using System.Collections.Generic;
// using UnityEngine.UI;
// using TMPro;
// using System.Collections;

// public class radioDialogueManager : MonoBehaviour
// {
//     //// ce script fait passer les lignes de dialogue en fonction de l'émission du moment
//     public List<radioSpeechEntry> radioShowEntries = new(); //on créé une liste des émissions radio
//     public TextMeshProUGUI radioSubUI;

//     void Start()
//     {
//         StartCoroutine(radioScriptLoop());
//         // placeholder list
//     }

//     IEnumerator radioScriptLoop()
//     {
        
//         foreach(radioSpeechEntry show in radioShowEntries)
//         {   

//                         
//         }
//     }
// }