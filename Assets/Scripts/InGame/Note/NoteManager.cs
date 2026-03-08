using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class NoteManager : MonoBehaviour
{
    private FrameChecker checker;
    public float score;
    public float maxCombo;
    public float combo;
    public float perfect;
    public float great;
    public float good;
    public float well;
    public float bad;
    public float miss;
    public float rate;
    public float ninety;
    public float eighty;
    public float seventy;
    public float sixty;
    public float fifty;
    public float fourty;
    public float thirty;
    public float twenty;
    public float ten;
    public float one;
    private float scorPerPerfect;
    GameManagement gm;
    // Start is called before the first frame update
    void Start()
    {
        gm = GameObject.Find("GameManagement").GetComponent<GameManagement>();
        score = 0f;
        scorPerPerfect = 100000f / gm.selectedMusic.noteNumber;
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void judge(GameObject note)
    {
        float msec = msCal(note);
        String judge;
        String color;
        bool countCombo;
        if (msec <= 42.0f)
        {
            judge = "PERFECT";
            color = "#29FFF2";
            countCombo = true;
            perfect += 1;
            score = score + scorPerPerfect;
        }
        else if (msec <= 52.0f)
        {
            judge = "GREAT";
            color = "#9521F6";
            countCombo = true;
            great += 1;
            ninety +=1;
            score = score + scorPerPerfect * 0.8f;
        }
        else if (msec <= 62.0f)
        {
            judge = "GREAT";
            color = "#9521F6";
            countCombo = true;
            great += 1;
            eighty +=1;
            score = score + scorPerPerfect * 0.633f;
        }
        else if (msec <= 72.0f)
        {
            judge = "GREAT";
            color = "#9521F6";
            countCombo = true;
            great += 1;
            seventy +=1;
            score = score + scorPerPerfect * 0.5f;
        }
        else if (msec <= 82.0f)
        {
            judge = "GOOD";
            color = "#69F86D";
            countCombo = true;
            good += 1;
            sixty += 1;
            score = score + scorPerPerfect * 0.4f;
        }
        else if (msec <= 92.0f)
        {
            judge = "GOOD";
            color = "#69F86D";
            countCombo = true;
            good += 1;
            fifty += 1;
            score = score + scorPerPerfect * 0.333f;
        }
        else if (msec <= 102.0f)
        {
            judge = "GOOD";
            color = "#69F86D";
            countCombo = true;
            good += 1;
            fourty += 1;
            score = score + scorPerPerfect * 0.3f;
        }
        else if (msec <= 112.0f)
        {
            judge = "GOOD";
            color = "#69F86D";
            countCombo = true;
            good += 1;
            thirty += 1;
            score = score + scorPerPerfect * 0.29f;
        }
        else if (msec <= 122.0f)
        {
            judge = "BAD";
            color = "#8E4B3C";
            countCombo = true;
            bad += 1;
            twenty += 1;
            score = score + scorPerPerfect * 0.286f;
        }
        else if (msec <= 122.0f)
        {
            judge = "BAD";
            color = "#8E4B3C";
            countCombo = true;
            bad += 1;
            ten += 1;
            score = score + scorPerPerfect * 0.25f;
        }
        else if (msec <= 132.0f)
        {
            judge = "BAD";
            color = "#8E4B3C";
            countCombo = true;
            bad += 1;
            one += 1;
            score = score + scorPerPerfect * 0.01f;
        }
        else
        {
            judge = "MISS";
            color = "#454444";
            countCombo = false;
            miss += 1;
        }
        if(combo > maxCombo) maxCombo = combo;
        if (countCombo) combo += 1; else combo = 0;
        rate = ((perfect * 100f) + (ninety * 90f) + (eighty * 80f) + (seventy * 70f) + (sixty * 60f) + (fifty * 50f) + 
        (fourty * 40f) + (thirty * 30f) + (twenty * 20f) + (ten * 10f) + one) / (perfect + great + good + bad + miss);
        Canvas canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
        Text text = canvas.GetComponentsInChildren<Text>()[0];
        text.transform.SetParent(canvas.transform, false);
        Text textComponent = text.GetComponent<Text>();
        gm.updateScore(score, combo ,maxCombo, perfect, great, good, bad, miss, rate);
        textComponent.text = "<color=" + color + ">" + judge + "</color>" + "\n<color=#FFFFFF>Combo:" + combo + "</color>" + "\nScore:" + 
        score.ToString("F0") + "\nRate:" + rate.ToString("F1") + "%";
        gameObject.GetComponent<NoteSync>().deleteFirstNote(note);
        Destroy(note);
        gm.updateScore(score, combo ,maxCombo, perfect, great, good, bad, miss, rate);
    }

    float msCal(GameObject note)
    {
        float noteSpeed = gm.noteSpeed;
        float msec = Math.Abs(note.transform.localScale.x - gameObject.GetComponent<RhythmGameController>().lineSize) / noteSpeed * 1000.0f;
        return msec;

    }
}
