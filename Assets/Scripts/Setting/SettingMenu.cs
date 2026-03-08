using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingMenu : MonoBehaviour
{
    public string targetSceneName = "MainMenu";
    GameManagement gameManager;
    public Scrollbar masterVolumescrollbar;
    public Scrollbar musicVolumescrollbar;
    public Scrollbar effectVolumescrollbar;
    public Scrollbar noteSpeedscrollbar;
    public GameObject alertWindow;
    public String previousScene;
    public int lineSelected = 0;
    public float noteSpeed;
    public float masterVol;
    public float musicVol;
    public float effevtVol;
    bool isValueUpdate;

    void Start()
    {
        isValueUpdate = false;
        alertWindow.SetActive(false);
        gameManager = GameObject.Find("GameManagement").GetComponent<GameManagement>();
        previousScene = gameManager.previousScene;
        noteSpeed = gameManager.noteSpeed;
        masterVol = gameManager.masterVol;
        musicVol = gameManager.musicVol;
        effevtVol = gameManager.effevtVol;
        lineSelect();
        gameObject.GetComponent<SettingScrollbarValueController>().UpdateValueText();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            clickLeft();
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            clickRight();
        }
        if (Input.GetKey(KeyCode.LeftShift))
        {
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                clickLeft();
            }
            if (Input.GetKey(KeyCode.RightArrow))
            {
                clickRight();
            }
        }
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (lineSelected > 0)
            {
                lineSelected -= 1;
            }
            else lineSelected = 3;
            lineSelect();
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (lineSelected < 3)
            {
                lineSelected += 1;
            }
            else lineSelected = 0;
            lineSelect();
        }
        if(Input.GetKeyDown(KeyCode.Escape)) {
            if(alertWindow.activeInHierarchy) {
                alertWindow.SetActive(false);
            } else {
                if(isValueUpdate) {
                    alertWindow.SetActive(true);
                } else {
                    SceneManager.LoadScene(previousScene);
                }
            }
        }
        if(Input.GetKeyDown(KeyCode.Return)) {
            if(!alertWindow.activeInHierarchy) {
                isValueUpdate = false;
                gameObject.GetComponent<SettingScrollbarValueController>().saveSetting();
            } else {
                SceneManager.LoadScene(previousScene);
            }
        }
    }

    void clickLeft()
    {
        isValueUpdate = true;
        switch (lineSelected)
        {
            case 0:
                if (masterVol >= 1f)
                {
                    masterVol -= 1f;
                    gameObject.GetComponent<SettingScrollbarValueController>().UpdateValueText();
                }
                break;
            case 1:
                if (musicVol >= 1f)
                {
                    musicVol -= 1f;
                    gameObject.GetComponent<SettingScrollbarValueController>().UpdateValueText();
                }
                break;
            case 2:
                if (effevtVol >= 1f)
                {
                    effevtVol -= 1f;
                    gameObject.GetComponent<SettingScrollbarValueController>().UpdateValueText();
                }
                break;
            case 3:
                if (noteSpeed * 10f >= 11f)
                {
                    noteSpeed = (noteSpeed * 10.0f - 1.0f) / 10.0f;
                    gameObject.GetComponent<SettingScrollbarValueController>().UpdateValueText();
                }
                break;
            default:
                break;
        }
    }
    void clickRight()
    {
        isValueUpdate = true;
        switch (lineSelected)
        {
            case 0:
                if (masterVol < 100f)
                {
                    masterVol += 1f;
                    gameObject.GetComponent<SettingScrollbarValueController>().UpdateValueText();
                }
                break;
            case 1:
                if (musicVol < 100f)
                {
                    musicVol += 1f;
                    gameObject.GetComponent<SettingScrollbarValueController>().UpdateValueText();
                }
                break;
            case 2:
                if (effevtVol < 100f)
                {
                    effevtVol += 1f;
                    gameObject.GetComponent<SettingScrollbarValueController>().UpdateValueText();
                }
                break;
            case 3:
                if (noteSpeed * 10 < 200f)
                {
                    noteSpeed = (noteSpeed * 10f + 1f) / 10f;
                    gameObject.GetComponent<SettingScrollbarValueController>().UpdateValueText();
                }
                break;
            default:
                break;
        }
    }
    void lineSelect()
    {
        GameObject.Find("GameManagement").GetComponent<AudioManager>().PlayEffect();
        masterVolumescrollbar.OnDeselect(null);
        musicVolumescrollbar.OnDeselect(null);
        effectVolumescrollbar.OnDeselect(null);
        noteSpeedscrollbar.OnDeselect(null);
        switch (lineSelected)
        {
            case 0:
                masterVolumescrollbar.OnSelect(null);
                return;
            case 1:
                musicVolumescrollbar.OnSelect(null);
                return;
            case 2:
                effectVolumescrollbar.OnSelect(null);
                return;
            case 3:
                noteSpeedscrollbar.OnSelect(null);
                return;
            default:
                return;
        }
    }
}