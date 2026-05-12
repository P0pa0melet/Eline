using UnityEngine;
using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;


public class CLICKTHEFISH : MonoBehaviour
{
    public TMP_Text indiceADN;


    //On click
    public void addADNPoint (int fishPoint){
        GameManager.Instance.AddFish(fishPoint);
        DisplayCounter();
    }

    private void DisplayCounter()
    {
        indiceADN.text = GameManager.Instance.CompteurFish.ToString();
    }

    public void ClickTheButton()
    {
        addADNPoint(1);
        DisplayCounter();
        QuestManager.Instance.AddProgress("1", 1);
        GameManager.Instance.IncrementClick();

    }
}
