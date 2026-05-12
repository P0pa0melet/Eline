using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class QuestUI : MonoBehaviour
{
    [Header("UI PIECES")] 
    //Our content inside scroll list?
    public Transform questListContent;
    //Public gam object for our quest entry prefab
    public GameObject questEntryPrefab;
    public GameObject objectiveTextPrefab;



    public Quest testQuest ;
    public int testQuestAmount;                            //so we can say how many quest we want to populate our log
    private List<QuestProgress> activeQuest = new();        //store this quest


    void Start()
    {
        for (int i = 0; i < testQuestAmount; i++)
        {
            QuestManager.Instance.AddQuest(testQuest);
        }

        UpdateQuestUI();
    }

    public void UpdateQuestUI()
    {
        //Destroy existing quest entries
        foreach(Transform child in questListContent)
        {
            Destroy(child.gameObject);
        }

        //Build quest entries
        foreach(var quest in activeQuest)
        {
            GameObject entry = Instantiate(questEntryPrefab, questListContent);     //We parent quest entry to our quest list
            TMP_Text questNameText = entry.transform.Find("QuestNameText").GetComponent<TMP_Text>();        //QuestNameText must be the exact orthograph as our game object holding the name of the quest
            Transform objectiveList = entry.transform.Find("ObjectiveList");    //Inside this quest entry prefab, find the child object called ObjectiveList

            questNameText.text = quest.quest.name;      //So thr quest we progress, we're gettni the quest detail from it, a,d then we grab the name

            foreach(var objective in quest.objectives)
            {
                GameObject objTextGO = Instantiate(objectiveTextPrefab, objectiveList);
                TMP_Text objText = objTextGO.GetComponent<TMP_Text>();
                objText.text = $"{objective.description} ({objective.currentAmount} /{objective.requiredAmount})";
            }
        }
    }
}


    



