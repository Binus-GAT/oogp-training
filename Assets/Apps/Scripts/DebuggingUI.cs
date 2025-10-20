using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DebuggingUI : MonoBehaviour
{
    public static DebuggingUI Instance { get; private set; }
    [SerializeField] private Text debugText;
    private string textToShow = "";
    private List<string> debugTextList = new List<string>();


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void LateUpdate()
    {
        ShowText();
        
    }

    private void ShowText()
    {
        foreach (string s in debugTextList)
        {
            textToShow += $"{s}\n";
        }

        debugText.text = textToShow;
        textToShow = "";
        debugTextList.Clear();
    }

    public void SetText(string value)
    {
        debugTextList.Add(value);
    }

}
