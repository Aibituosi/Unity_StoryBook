using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionManager : MonoBehaviour
{
    
    [SceneName]
    public string startScene;

    public bool isLoadFirst;

    public CanvasGroup fadeCanvasGroup;

    public float fadeDuration;

    private bool isFade;

    public static TransitionManager Instance;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (startScene != null && isLoadFirst)
        {
            Transition(String.Empty, startScene);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif 
        }
    }

    


    public void Transition(string from, string to)
    {
        if (!isFade)
            StartCoroutine(TransitionToScene(from, to));

    }

    private IEnumerator TransitionToScene(string from, string to)
    {
        yield return Fade(1);
        if(from != string.Empty)
        {
            EventHandler.CallBeforeSceneUnloadEvent();

            yield return SceneManager.UnloadSceneAsync(from);
        }

        yield return SceneManager.LoadSceneAsync(to, LoadSceneMode.Additive);

      
        Scene newScene = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
        SceneManager.SetActiveScene(newScene);

        EventHandler.CallAfterSceneLoadedEvent();
        yield return Fade(0);
    }

    
    public void ReloadScene(string targetSceneName)
    {
        //if (!isFade)
        StartCoroutine(ReloadSceneCoroutine(targetSceneName));
        
    }

    private IEnumerator ReloadSceneCoroutine(string targetSceneName)
    {
        yield return Fade(1);


        // 先卸载旧场景
        if (SceneManager.GetSceneByName(targetSceneName).isLoaded)
        {
            AsyncOperation unloadOperation = SceneManager.UnloadSceneAsync(targetSceneName);
            yield return unloadOperation;
        }

        // 重新加载场景（additive模式保持其他场景存在）
        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(targetSceneName, LoadSceneMode.Additive);
        yield return loadOperation;

        // 可选：设置新场景为活动场景
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(targetSceneName));

        yield return Fade(0);
       
    }
    /// <summary>
    /// 淡入淡出场景
    /// </summary>
    /// <param name="targetAlpha">1为黑，0为白</param>
    /// <returns></returns>
    private IEnumerator Fade(float targetAlpha)
    {
        isFade = true;

        fadeCanvasGroup.blocksRaycasts = true;

        float speed = Mathf.Abs(fadeCanvasGroup.alpha - targetAlpha) / fadeDuration;

        while (!Mathf.Approximately(fadeCanvasGroup.alpha, targetAlpha))
        {
            fadeCanvasGroup.alpha = Mathf.MoveTowards(fadeCanvasGroup.alpha, targetAlpha, speed * Time.deltaTime);
            yield return null;
        }

        fadeCanvasGroup.blocksRaycasts = false;

        isFade = false;
    }

}
