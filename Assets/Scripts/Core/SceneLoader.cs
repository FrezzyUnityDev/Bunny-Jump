using UnityEngine.SceneManagement;
using System;

public static class SceneLoader
{
    public static void Load(string sceneName, Action onLoaded = null)
    {
        if (onLoaded != null)
        {
            void OnSceneLoaded(Scene scene, LoadSceneMode mode)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
                onLoaded.Invoke();
            }

            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        SceneManager.LoadScene(sceneName);
    }
}