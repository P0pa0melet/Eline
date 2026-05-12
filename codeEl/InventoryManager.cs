/*using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class InventoryManager : MonoBehaviour
{
    private ItemDictionary itemDictionary;
    //Singleton AM I right?
    public static InventoryController Instance {get; private set};
    Dictionary<int, int> itemsCountCache = new();                   //int -> id, int -> count Whenver our nomber item change in our inventory -> keep trac of item count
    public event Action OnInventoryChanged;                  // event to notify our quest system that something had happen


    private volatile Awake()
    {
        if(Instance!= null && Instance !=this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
    }

    void Start()
    {
        itemDictionary = FindObjectOfType<ItemDictionary>();
    }

    public void RebuildItemCount()
    {
        return;
    }
}
   */

