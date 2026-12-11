using UnityEngine;

public class NavSiteChange : MonoBehaviour
{
    ////ce script permet de passer d'un site à un autre sur une même page internet (enable/disable tel ou tel panel)
    private GameObject currentPanel;
    [SerializeField] GameObject siteAxiome;
    [SerializeField] GameObject siteAgram;
    void Start()
    {
        currentPanel = siteAxiome;
        currentPanel.SetActive(true);
        siteAgram.SetActive(false);
    }

    public void ChangeSite(GameObject targetCanva) // changer de site internet sur le navigateur
    {
        if(targetCanva != currentPanel)
        {
            siteAgram.SetActive(false);
            currentPanel = targetCanva;
            currentPanel.SetActive(true);
        }
    }

    public void ChangeArticle(RectTransform targetArticle) // changer de page sur le site
    {
        targetArticle.SetAsLastSibling();
    }
    
}
