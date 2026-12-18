using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.UI;

public class NavSiteChange : MonoBehaviour
{
    ////ce script permet de passer d'un site à un autre sur une même page internet (enable/disable tel ou tel panel)
    public UnityEngine.UI.Image navImg;
    private GameObject currentPanel;
    [SerializeField] private GameObject siteAxiome;
    [SerializeField] private GameObject siteAgram;
    [SerializeField] private Sprite axiomNavSelect;
    [SerializeField] private Sprite agramNavSelect;

    void Start()
    {
        currentPanel = siteAxiome;
        currentPanel.SetActive(true);
        siteAgram.SetActive(false);
        navImg.sprite = axiomNavSelect;
    }

    public void ChangeSite(GameObject targetCanva) // changer de site internet sur le navigateur
    {
        if(targetCanva != currentPanel)
        {
            currentPanel.SetActive(false);
            currentPanel = targetCanva;
            currentPanel.SetActive(true);
            if(targetCanva == siteAgram)
            {
                navImg.sprite = agramNavSelect;
            }
            else
            {
                navImg.sprite = axiomNavSelect;
            }
        }
    }

    public void ChangeArticle(RectTransform targetArticle) // changer de page sur le site
    {
        targetArticle.SetAsLastSibling();
    }
    
}
