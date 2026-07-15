using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class JournalPage2 : MonoBehaviour
{
    [SerializeField] public Button mapButton;
    [SerializeField] public Button menuButton;
    [SerializeField] public Button previousButton;
    [SerializeField] public Button nextButton;
    [SerializeField] public Button birdButton;
    //[SerializeField] public Button crabButton;
    //[SerializeField] public Button frogButton;
    //[SerializeField] public Button owlButton;

    public GameObject birdColor;
    //public GameObject crabColor;
    //public GameObject frogColor;
    //public GameObject owlColor;

    private bool isNotOnIsland;

    void Start()
    {
        menuButton.onClick.AddListener(menu);
        mapButton.onClick.AddListener(map);
        previousButton.onClick.AddListener(previous);
        nextButton.onClick.AddListener(next);
        birdButton.onClick.AddListener(bird);
        //crabButton.onClick.AddListener(crab);
        //frogButton.onClick.AddListener(frog);
        //owlButton.onClick.AddListener(owl);

        GameObject[] colorList = new GameObject[] {birdColor};

        if (GameManager.Instance != null)
        {
            for (int i = 0; i < 1; i++)
            {
                if (GameManager.Instance.unlocked[i+4])
                {
                    colorList[i].SetActive(true);
                }
            }
        }
        else
        {
            Debug.LogError("GameManager instance not found!");
        }

        LoadState();
    }

    public void menu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void map()
    {
        if (isNotOnIsland)
        {
            SceneManager.LoadScene("NotOnIslandMap");
        }
        else
        {
            SceneManager.LoadScene("OnIslandMap");
        }
    }

    public void previous()
    {
        SceneManager.LoadScene("JournalPage1");
    }

    public void next()
    {
        SceneManager.LoadScene("JournalPage1");
    }

    public void bird()
    {
        if (birdColor.activeSelf)
        {
            GameManager.Instance.ar_id = 4;
            SceneManager.LoadScene("Individual");
            //SceneManager.LoadScene("ARDisplay");
        }
    }

    /*
    public void crab()
    {
        if (crabColor.activeSelf)
        {
            GameManager.Instance.ar_id = 1;
            SceneManager.LoadScene("JournalView");
        }
    }

    public void frog()
    {
        if (frogColor.activeSelf)
        {
            GameManager.Instance.ar_id = 2;
            SceneManager.LoadScene("JournalView");
        }
    }

    public void owl()
    {
        if (owlColor.activeSelf)
        {
            GameManager.Instance.ar_id = 3;
            SceneManager.LoadScene("JournalView");
        }
    }
    */

    private void LoadState()
    {
        if (PlayerPrefs.HasKey("IsNotOnIsland"))
        {
            isNotOnIsland = PlayerPrefs.GetInt("IsNotOnIsland") == 1;
        }
        else
        {
            isNotOnIsland = false; // 默认设置为 false
        }
    }
}
