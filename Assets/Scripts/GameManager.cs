using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool[] unlocked = new bool[] { false, false, false, false, false };
    public int ar_id;

    // 新增变量
    public bool hasAcknowledged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadUnlockedStates(); // 加载数据
        }
        else
        {
            Destroy(gameObject);
        }
        ResetAcknowledgedState(); // 重置 hasAcknowledged 状态
    }

    private void OnApplicationQuit()
    {
        SaveUnlockedStates(); // 保存数据
    }

    public void SaveUnlockedStates()
    {
        for (int i = 0; i < unlocked.Length; i++)
        {
            PlayerPrefs.SetInt("unlocked_" + i, unlocked[i] ? 1 : 0);
        }
        PlayerPrefs.Save(); // 确保数据被写入
    }

    private void LoadUnlockedStates()
    {
        for (int i = 0; i < unlocked.Length; i++)
        {
            unlocked[i] = PlayerPrefs.GetInt("unlocked_" + i, 0) == 1; // 默认值为 false
        }

    }

    // 新增重置方法
    public void ResetUnlockedStates()
    {
        unlocked = new bool[] { false, false, false, false, false }; // 重置为初始状态
        SaveUnlockedStates(); // 保存新的状态
    }

    // 新增重置 hasAcknowledged 状态的方法
    public void ResetAcknowledgedState()
    {
        hasAcknowledged = false; // 每次游戏启动时重置为 false
        PlayerPrefs.SetInt("hasAcknowledged", 0); // 保存 hasAcknowledged 状态
        PlayerPrefs.Save(); // 确保数据被写入
    }
}