using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SceneName]
    public string currentSceneName;

    public bool isFadeAnimation = false;
    public bool isMagnifier = false;
    
    
    public List<string> sceneNames = new ();
    
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
     
        DontDestroyOnLoad(gameObject);
    }

    public string GetPreviousSceneName()
    {
        for (int i = 0; i < sceneNames.Count; i++)
        {
            if (currentSceneName == sceneNames[i])
            {
                if (i == 0)
                {
                    return null;
                }
                return sceneNames[i-1];
            }
        }
        return null;
    }

}
