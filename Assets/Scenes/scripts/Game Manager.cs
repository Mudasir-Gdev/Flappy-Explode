using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public  static GameManager instance;

    [SerializeField] private GameObject gameOverPanel;



    float elapsedTime = 0f;
    float duration = 180f;

    public bool stop = false; 

    public float score;
    public bool scoreUp =false;
    void Awake()
    {
        instance = this;
    }

    void Start()
    {

    }
    public void quitGame()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                Application.Quit();
        #endif
    }
    public void Restart()
    {
        SceneManager.LoadScene(1);
    }
    
    public void Menu()
    {
        SceneManager.LoadScene(0);
    }
    private void Update()
    {
        if (!stop)
        {
            score += Time.deltaTime * 10;
            if (scoreUp)
            {
                score += 5;
                scoreUp = false;
            }
        }

    }
    public void Play()
    {
        Time.timeScale = Mathf.Lerp(1,3,elapsedTime/duration);
    }
    //public void pause()
    //{
    //     Time.timeScale = 0f;
    //}


    public void gameOver()
    {
        gameOverPanel.SetActive(true);
        stop = true;
    }
    
}
