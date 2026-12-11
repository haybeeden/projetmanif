using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class radioDialogueManager : MonoBehaviour
{
    //// ce script fait passer les lignes de dialogue en fonction de l'émission du moment
    public List<radioSpeechEntry> radioShowEntry = new(); //on créé une liste des émissions radio
    public TextMeshProUGUI radioSubUI;

    void Start()
    {
        StartCoroutine(radioScriptLoop());
        // placeholder list
    }

    IEnumerator radioScriptLoop()
    {
        
        foreach(radioSpeechEntry show in radioShowEntry)
        {   
            foreach(var line in show.radioShow)
            {
                Restart:
                Debug.Log("Tentative de passer un dialogue");
                if(line.lineTxt != "")
                {
                    if(line.lineTime != 0)
                    {
                        Debug.Log("Dialogue correct");
                        radioSubUI.text = line.lineTxt;
                        yield return new WaitForSeconds(line.lineTime); // attends lineTime secondes avant de passer à la prochaine ligne
                    }
                }
                else goto Restart;
            }            
        }
    }
}