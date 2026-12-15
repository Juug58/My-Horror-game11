using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CodePanel : MonoBehaviour
{
    int numb;
    public SafeBox safeBox;
    public void AddNumber(Text text)
    {
        numb = int.Parse(text.text);
        if (numb < 9)
        {
            numb++;
        }
        else
        {
            numb = 0;
        }

        text.text = numb.ToString();
        safeBox.CheckCode();
    }
    public void DecreaseNumber(Text text)
    {
        numb = int.Parse(text.text);
        if (numb < 9)
        {
            numb--;
        }
        else
        {
            numb = 0;
        }

        text.text = numb.ToString();
        safeBox.CheckCode();
    }
    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
