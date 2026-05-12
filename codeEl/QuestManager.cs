using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;
    [SerializeField] private QuestUI questUI; // To call the methode

    public List<QuestProgress> activeQuests = new();

    private void Awake()
    {
        Instance = this;
    }

    public void AddQuest(Quest quest)
    {
        activeQuests.Add(new QuestProgress(quest));
    }

    public void AddProgress(string objectiveID, int amount)
    {
        foreach(var quest in activeQuests)
        {
            foreach(var objective in quest.objectives)
            {
                if(objective.objectiveID == objectiveID)
                {
                    objective.currentAmount += amount;

                    if(objective.IsCompleted)
                    {
                        Debug.Log("Objective complete!");
                    }
                }
            }
        }

        questUI.UpdateQuestUI();
    }
}