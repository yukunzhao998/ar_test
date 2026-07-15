using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Learn : MonoBehaviour
{
    //[SerializeField] public Button menuButton;
    //[SerializeField] public Button journalButton;
    [SerializeField] public Button exitButton;
    [SerializeField] public Button nextFactButton;
    [SerializeField] public Button nextAnimalButton;
    [SerializeField] public Button previousAnimalButton;
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private Button closeButton;

    public GameObject mudskipper1;
    public GameObject crab1;
    public GameObject frog1;
    public GameObject owl1;
    public GameObject bird1;
    public GameObject mudskipper2;
    public GameObject crab2;
    public GameObject frog2;
    public GameObject owl2;
    public GameObject bird2;

    private GameObject[] animalList1; // 将animalList定义为类的成员变量
    private GameObject[] animalList2;

    void Start()
    {
        animalList1 = new GameObject[] { mudskipper1, crab1, frog1, owl1, bird1 }; // 初始化animalList
        animalList2 = new GameObject[] { mudskipper2, crab2, frog2, owl2, bird2 };
        for (int i = 0; i < animalList1.Length; i++)
        {
            animalList1[i].SetActive(false);
            animalList2[i].SetActive(false);
        }
        animalList1[GameManager.Instance.ar_id].SetActive(true);

        //menuButton.onClick.AddListener(menu);
        //journalButton.onClick.AddListener(Journal);
        exitButton.onClick.AddListener(exit);
        nextFactButton.onClick.AddListener(nextFact);
        nextAnimalButton.onClick.AddListener(nextAnimal);
        previousAnimalButton.onClick.AddListener(previousAnimal);
        closeButton.onClick.AddListener(ClosePopup);
    }

    public void exit()
    {
        SceneManager.LoadScene("Individual"); 
    }

        public void menu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    
    public void Journal()
    {
        SceneManager.LoadScene("JournalPage1");
    }

    public void nextFact()
    {
        if (animalList1[GameManager.Instance.ar_id].activeSelf)
        {
            animalList1[GameManager.Instance.ar_id].SetActive(false);
            animalList2[GameManager.Instance.ar_id].SetActive(true);
        }
        else
        {
            animalList2[GameManager.Instance.ar_id].SetActive(false);
            animalList1[GameManager.Instance.ar_id].SetActive(true);
        }

    }

    public void nextAnimal()
    {
        if (!unlockedMoreThanOne(GameManager.Instance.unlocked))
        {
            popupPanel.SetActive(true);
            return; // 如果没有已解锁的对象，返回
        }

        animalList1[GameManager.Instance.ar_id].SetActive(false);
        animalList2[GameManager.Instance.ar_id].SetActive(false);
        int nextIndex = GameManager.Instance.ar_id; // 使用int类型
        do
        {
            nextIndex++; // 递增索引
            if (nextIndex >= animalList1.Length) // 如果超出数组范围，循环回到0
            {
                nextIndex = 0;
            }
        } while (!GameManager.Instance.unlocked[nextIndex]); // 继续查找，直到找到下一个已解锁的对象
        
        GameManager.Instance.ar_id = nextIndex;
        animalList1[nextIndex].SetActive(true);
    }

    public void previousAnimal()
    {
        if (!unlockedMoreThanOne(GameManager.Instance.unlocked))
        {
            popupPanel.SetActive(true);
            return;
        }

        animalList1[GameManager.Instance.ar_id].SetActive(false);
        animalList2[GameManager.Instance.ar_id].SetActive(false);
        int previousIndex = GameManager.Instance.ar_id; // 使用int类型
        do
        {
            previousIndex--; // 递减索引
            if (previousIndex < 0) // 如果超出数组范围，循环到最后一个
            {
                previousIndex = animalList1.Length - 1;
            }
        } while (!GameManager.Instance.unlocked[previousIndex]); // 继续查找，直到找到上一个已解锁的对象
        
        GameManager.Instance.ar_id = previousIndex;
        animalList1[previousIndex].SetActive(true);
    }

    public bool unlockedMoreThanOne(bool[] boolArray)
    {
        int trueCount = 0; // 初始化计数器

        // 遍历数组
        foreach (bool value in boolArray)
        {
            if (value) // 如果值为 true
            {
                trueCount++; // 计数加 1
            }
        }

        // 返回是否只有一个 true
        return trueCount > 1;
    }

    private void ClosePopup()
    {
        popupPanel.SetActive(false);
    }
}
