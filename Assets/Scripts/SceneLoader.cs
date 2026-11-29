using UnityEngine;
using UnityEngine.SceneManagement; // Обязательно подключить это пространство имен

public class SceneLoader : MonoBehaviour
{

    public static SceneLoader Instance { get; private set; }

    public void GoToScene(string sceneName)
    {
        // Загрузка по имени сцены (без расширения .unity)
        SceneManager.LoadScene(sceneName);
    }

    public void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Instance = this;
    }

}