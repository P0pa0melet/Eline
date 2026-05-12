using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;


[CreateAssetMenu(menuName="Quests/Quest")]

public class Quest : ScriptableObject
{
    public string questID;
    public string questName;
    public string description;
    public List<QuestObjective> objectives;


    //Called when scriptableobj is edited
    private void OnValidate()
    {
        if (string.IsNullOrEmpty(questID))
        {
            questID = questName + Guid.NewGuid().ToString();  // Create a unic quest ID for each quest
        }
    }

    //Save in our systeme
    


}

[System.Serializable]
public class QuestObjective
{
    public string objectiveID; //This id use to match with item id that you need to collect.  Unic identifies of what our objectiove is
    public string description; // Click 100 times ...
    public ObjectiveType type ;
    public int requiredAmount ;
    public int currentAmount;

    public bool IsCompleted => currentAmount >= requiredAmount;


}

public enum ObjectiveType { ReachClick, ReachPoint }

[System.Serializable]

public class QuestProgress              //Cloning the quest to change it. 
{
    public Quest quest;
    public List<QuestObjective> objectives;

    //Constructor
    public QuestProgress(Quest quest)
    {
        this.quest = quest;
        objectives = new List<QuestObjective>();

        //Copy to avoid mofidy the original quest
        foreach(var obj in quest.objectives) 
        {
            objectives.Add(new QuestObjective
            {
                objectiveID = obj.objectiveID,            
                description = obj.description, 
                type = obj.type,
                requiredAmount = obj.requiredAmount,
                currentAmount = 0                           // Instanciate the quest
            });
        }

    }
    
    //Have we completed the whole quest? 
    public bool IsCompleted => objectives.TrueForAll(o => o.IsCompleted) ;  //smt smt smt => smt smt  --> can read the varibale in other script but cannot modify it
    public string QuestID => quest.questID ;

}