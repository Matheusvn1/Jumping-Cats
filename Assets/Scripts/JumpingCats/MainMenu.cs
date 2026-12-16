using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameObject howToPlayPanel;

    [Header("Cat select")]
    public Image catPreview;
    public Sprite[] catSprites; 

    public static int SelectedCat; 
    public static bool OpenCatSelect; 

    void Start()
    {
        if (howToPlayPanel) howToPlayPanel.SetActive(false);
        ShowCat();

        if (OpenCatSelect)
        {
            OpenCatSelect = false;
            if (catPreview) catPreview.gameObject.SetActive(true);
        }
    }

    public void Play()
    {
        SceneManager.LoadScene("Game");
    }

    public void ShowHowToPlay(bool show)
    {
        howToPlayPanel.SetActive(show);
    }

    public void NextCat()
    {
        SelectedCat = (SelectedCat + 1) % catSprites.Length;
        ShowCat();
    }

    public void PrevCat()
    {
        SelectedCat = (SelectedCat - 1 + catSprites.Length) % catSprites.Length;
        ShowCat();
    }

    void ShowCat()
    {
        if (catPreview && catSprites.Length > 0) catPreview.sprite = catSprites[SelectedCat];
    }

    public void Quit()
    {
        Application.Quit(); 
    }
}
