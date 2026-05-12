using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;


public class PhitoplanctonUpgrade : MonoBehaviour
{
    public string questName;
    public string description;
    
    [Header("IntRecompense")]
    public int pointCost;
    public float multiplicatorReward;
    public bool poisson1 = false;

    private bool unlock = false ;



    public void ClickPhytoplancton()
    {
        if (GameManager.Instance.CompteurFish < pointCost)
        {
            Debug.Log("Not enough point sowwy D:");
        }
        else if(!unlock)
        {
            GameManager.Instance.RemoveFish(pointCost);
            GameManager.Instance.UpgradeMultiplicator(multiplicatorReward);
            unlock = true;
            poisson1 = true;
        }
        else
        {
            Debug.Log(questName + "Already unlocked bozo");
        }
    }





}
