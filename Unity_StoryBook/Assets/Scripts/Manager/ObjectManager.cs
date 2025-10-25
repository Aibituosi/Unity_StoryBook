using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectManager : MonoBehaviour
{
 
   
    private Dictionary<string, bool> interactiveStateDict = new Dictionary<string, bool>();
    private Dictionary<string, bool> draggableObjectStateDict = new Dictionary<string, bool>();
    private Dictionary<string, bool> oneWayDraggableObject2DObjectStateDict = new Dictionary<string, bool>();
    
    
    private Dictionary<string, int> sunControllerStateDict = new Dictionary<string, int>();
    private Dictionary<string, int> colorTreeStateDict = new Dictionary<string, int>();
  




    private void OnEnable()
    {
        EventHandler.BeforeSceneUnloadEvent += OnBeforeSceneUnloadEvent;
        EventHandler.AfterSceneLoadedEvent += OnAfterSceneLoadedEvent;
      
    }



    private void OnDisable()
    {
        EventHandler.BeforeSceneUnloadEvent -= OnBeforeSceneUnloadEvent;
        EventHandler.AfterSceneLoadedEvent -= OnAfterSceneLoadedEvent;
     
    }





    private void OnBeforeSceneUnloadEvent()
    {
     

        foreach (var item in FindObjectsOfType<Interactive>())
        {
            if (interactiveStateDict.ContainsKey(item.name))
            {

                interactiveStateDict[item.name] = item.isDone;
            }
            else
            {
                interactiveStateDict.Add(item.name, item.isDone);
            }
                
        }
        
     
    }

    private void OnAfterSceneLoadedEvent()
    {
     
       

        foreach (var item in FindObjectsOfType<Interactive>())
        {
            if (interactiveStateDict.ContainsKey(item.name))
            {

                item.isDone = interactiveStateDict[item.name] ;
            }
            else
            {
                interactiveStateDict.Add(item.name, item.isDone);
            }
        }

       
    }

   
}
