using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI clockUI;
    public TextMeshProUGUI scoreUI;


    [SerializeField] private TimeManager t;

    [SerializeField] private bool ringscore;

    public Button restart;
    public Button menu;
    
    void Update()
    {
        
        clockUI.text= Convert.ToString(Convert.ToInt32(t.currentT));
        scoreUI.text = Convert.ToString(Convert.ToInt32(GameManager.instance.score));
        //restart.onClick.AddListener(() => GameManager.instance.Restart());
        //menu.onClick.AddListener(() => GameManager.instance.Menu());
    }
}
