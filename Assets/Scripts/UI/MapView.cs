using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MapView : MonoBehaviour
{
    [SerializeField] public Button journalButton;
    [SerializeField] public Button menuButton;
    [SerializeField] public Button mudskipperButton;
    [SerializeField] public Button crabButton;
    [SerializeField] public Button frogButton;
    [SerializeField] public Button owlButton;
    [SerializeField] public Button birdButton;

    public Button[] buttonList; 
    public string[] imagePath = new string[] 
    {
        "UI/map/2D Icons V2/mudskipper_noBG_02",
        "UI/map/2D Icons V2/crab_noBG_02",
        "UI/map/2D Icons V2/frog_noBG_02",
        "UI/map/2D Icons V2/owl_noBG_02",
        "UI/map/2D Icons V2/bird_noBG_02"
    };

    [SerializeField] private GameObject onIslandPanel;
    [SerializeField] private Button closeOnIslandButton;
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private Button closeButton;

    private bool[] hasShownPopup = new bool[5];

    void Start()
    {
        buttonList = new Button[] { mudskipperButton, crabButton, frogButton, owlButton, birdButton };

        menuButton.onClick.AddListener(menu);
        journalButton.onClick.AddListener(journal);
        mudskipperButton.onClick.AddListener(clickMudskipper);
        crabButton.onClick.AddListener(clickCrab);
        frogButton.onClick.AddListener(clickFrog);
        owlButton.onClick.AddListener(clickOwl);
        birdButton.onClick.AddListener(clickBird);

        closeOnIslandButton.onClick.AddListener(CloseOnIslandPanel);
        closeButton.onClick.AddListener(ClosePopup);

        if (GameManager.Instance != null)
        {
            for (int i = 0; i < 5; i++)
            {
                if (GameManager.Instance.unlocked[i])
                {
                    changeImage(imagePath[i],buttonList[i]);
                }
            }
        }
        else
        {
            Debug.LogError("GameManager instance not found!");
        }

        popupPanel.SetActive(false);
    }

    public void changeImage(string path, Button button)
    {
        Sprite newSprite = Resources.Load<Sprite>(path);
        if (newSprite != null)
        {
            Image buttonImage = button.GetComponent<Image>();
            buttonImage.sprite = newSprite;
        }
        else
        {
            Debug.LogError("Image not found at path: " + path);
        }
    }

    public void menu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void journal()
    {
        SceneManager.LoadScene("JournalPage1");
    }

    public void mudskipper()
    {
        if (!GameManager.Instance.unlocked[0])
        {
            GameManager.Instance.unlocked[0] = true;
            changeImage(imagePath[0], mudskipperButton);
            ShowPopup(0);
            GameManager.Instance.SaveUnlockedStates(); // 保存状态
        }
    }

    public void crab()
    {   
        if (!GameManager.Instance.unlocked[1])
        {
            GameManager.Instance.unlocked[1] = true;
            changeImage(imagePath[1], crabButton);
            ShowPopup(1);
            GameManager.Instance.SaveUnlockedStates(); // 保存状态
        }
    }

    public void frog()
    {   
        if (!GameManager.Instance.unlocked[2])
        {
            GameManager.Instance.unlocked[2] = true;
            changeImage(imagePath[2], frogButton);
            ShowPopup(2);
            GameManager.Instance.SaveUnlockedStates(); // 保存状态
        }
    }

    public void owl()
    {       
        if (!GameManager.Instance.unlocked[3])
        {
            GameManager.Instance.unlocked[3] = true;
            changeImage(imagePath[3], owlButton);
            ShowPopup(3);
            GameManager.Instance.SaveUnlockedStates(); // 保存状态
        }
    }

    public void bird()
    {
        if (!GameManager.Instance.unlocked[4])
        {
            GameManager.Instance.unlocked[4] = true;
            changeImage(imagePath[4], birdButton);
            ShowPopup(4);
            GameManager.Instance.SaveUnlockedStates(); // 保存状态
        }
    }

    public void clickMudskipper()
    {
        if (GameManager.Instance.unlocked[0])
        {
            GameManager.Instance.ar_id = 0;
            SceneManager.LoadScene("Individual");
            return;
        }
    }

    public void clickCrab()
    {
        if (GameManager.Instance.unlocked[1])
        {
            GameManager.Instance.ar_id = 1;
            SceneManager.LoadScene("Individual");
            return;
        }
    }

    public void clickFrog()
    {
        if (GameManager.Instance.unlocked[2])
        {
            GameManager.Instance.ar_id = 2;
            SceneManager.LoadScene("Individual");
            return;
        }
    }

    public void clickOwl()
    {
        if (GameManager.Instance.unlocked[3])
        {
            GameManager.Instance.ar_id = 3;
            SceneManager.LoadScene("Individual");
            return;
        }
    }

    public void clickBird()
    {
        if (GameManager.Instance.unlocked[4])
        {
            GameManager.Instance.ar_id = 4;
            SceneManager.LoadScene("Individual");
            return;
        }
    }

    private void ShowPopup(int index)
    {
        if (!hasShownPopup[index])
        {
            popupPanel.SetActive(true);
            hasShownPopup[index] = true;
        }
    }

    private void CloseOnIslandPanel()
    {
        onIslandPanel.SetActive(false);
    }

    private void ClosePopup()
    {
        popupPanel.SetActive(false);
    }
}