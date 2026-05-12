using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using TMPro;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    //The  point 
    [Header("Parti point")]
    [SerializeField] private int compteurFish;

    public int CompteurFish => compteurFish;
    private float multiplicateur = 1f;
    public float Multiplicateur => multiplicateur;

    //The number of time we click by mano
    [Header("Parti click")]
    [SerializeField] private int compteurClick;

    public int CompteurClick => compteurClick;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public void UpgradeMultiplicator(float amount)
    {
        multiplicateur += amount;
    }

    public void DowngradeMultiplicator(float amount)
    {
        multiplicateur -= amount;
    }

    public void AddFish(int amount)
    {
        compteurFish += (int)(amount * multiplicateur);
    }

    public void RemoveFish(int amount)
    {
        compteurFish -= amount;
    }


    public void IncrementClick()
    {
        compteurClick += 1;
    }

}