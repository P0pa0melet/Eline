using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;


public class AddingCorrailUpgrade : MonoBehaviour
{
    public string questName;
    public string description;
    
    [Header("IntRecompense")]
    public int pointCost;
    public float multiplicatorReward;
    [SerializeField] private CanvasGroup panel;

    private bool unlock = false ;


    void Start()
    {
        ShowPanel();
    }

    public void ClickCorail()
    {
        if (GameManager.Instance.CompteurFish < pointCost)
        {
            Debug.Log("Not enough point sowwy D:");
        }
        else if(!unlock)
        {
            GameManager.Instance.RemoveFish(pointCost);
            panel.alpha = 1f;
            GameManager.Instance.UpgradeMultiplicator(multiplicatorReward);
            unlock = true;
        }
        else
        {
            Debug.Log(questName + "Already unlocked bozo");
        }
    }

    public void ShowPanel()
    {
        panel.alpha = 0f;
        panel.blocksRaycasts = true;
    }




}
