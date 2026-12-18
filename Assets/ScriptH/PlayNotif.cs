using UnityEngine;

public class PlayNotif : MonoBehaviour
{
    private AudioSource audioSource;
    public AudioClip soundNotif;
    private bool hasPlayedOnce = false;

    void Start()
    {
        audioSource = GameObject.FindGameObjectWithTag("AudioSource").GetComponent<AudioSource>();
    }

    public void PlayNotifSound()
    {
        if(!hasPlayedOnce){
            Debug.Log("sound should play");
            audioSource.PlayOneShot(soundNotif);
            hasPlayedOnce = true;
        }
    }
}
