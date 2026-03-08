using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NoteSync : MonoBehaviour
{
    public GameObject notePrefab; // 노트의 프리팹
    public float noteSpeed; // 크기 변화 속도 조절용 변수
    public float maxSize;
    public float minSize; // 최소 크기 감지용 변수
    public float lineSize;
    public float adjustTiming;
    public double currentTime;
    public int previousNumber;

    public List<GameObject> notesLU = new List<GameObject>();
    public List<GameObject> notesLD = new List<GameObject>();
    public List<GameObject> notesRU = new List<GameObject>();
    public List<GameObject> notesRD = new List<GameObject>();
    float noteCreateTiming;
    GameManagement gameManager;

    private List<double> chaebo;
    private List<double> processedTimes = new List<double>();
    public double musicStartTime;
    private bool isMusicRun;

    
    void Start()
    {
        gameManager = GameObject.Find("GameManagement").GetComponent<GameManagement>();
        chaebo = gameManager.selectedMusic.normal_notes;
        noteSpeed = gameManager.noteSpeed;
        maxSize = gameManager.maxSize;
        minSize = gameManager.minSize;
        lineSize = gameManager.lineSize;
        adjustTiming = gameManager.adjustTiming;
        noteCreateTiming = (maxSize - lineSize) / noteSpeed;
        musicStartTime = AudioSettings.dspTime;
        GameObject.Find("GameManagement").GetComponent<AudioManager>().loadSong();
    }
    
    void Update()
    {
        if(isMusicRun) {
            currentTime = GameObject.Find("GameManagement").GetComponent<AudioManager>().musicSource.timeSamples / ((double) gameManager.selectedMusic.song.frequency) +3.0;
        } else {
            currentTime = AudioSettings.dspTime - musicStartTime;
        }
        if(currentTime >= 3.0 && !isMusicRun) {
            isMusicRun = true;
            GameObject.Find("GameManagement").GetComponent<AudioManager>().PlayMusic();
        }
        foreach (double timeInSeconds in chaebo)
        {
            if (processedTimes.Contains(timeInSeconds))
                continue;
            if (currentTime >= timeInSeconds + 3.0 - noteCreateTiming) {
                processedTimes.Add(timeInSeconds);
                SpawnNoteAtTime();
            }
        }
        if(currentTime - 2.0 >= gameManager.selectedMusic.song.length) {
            Invoke("loadGameResult", 2.4f);
        }
    }
    public void loadGameResult() {
        SceneManager.LoadScene("GameResult");
    }
    public void deleteFirstNote(GameObject firstNote)
    {
        notesLU.Remove(firstNote);
        notesLD.Remove(firstNote);
        notesRU.Remove(firstNote);
        notesRD.Remove(firstNote);
    }
    void SpawnNoteAtTime()
    {
        int randomCase;
        do{
            randomCase = UnityEngine.Random.Range(0, 4);
        } while (randomCase == previousNumber);
        previousNumber = randomCase;
        GameObject note;

        switch (randomCase)
        {
            case 0:
                note = Instantiate(notePrefab, new Vector3(-4.0f, 2.0f, 0f), Quaternion.identity);
                note.transform.localScale = new Vector3(maxSize, maxSize, maxSize);
                notesLU.Add(note);
                break;
            case 1:
                note = Instantiate(notePrefab, new Vector3(-4.0f, -2.0f, 0f), Quaternion.identity);
                note.transform.localScale = new Vector3(maxSize, maxSize, maxSize);
                notesLD.Add(note);
                break;
            case 2:
                note = Instantiate(notePrefab, new Vector3(4.0f, 2.0f, 0f), Quaternion.identity);
                note.transform.localScale = new Vector3(maxSize, maxSize, maxSize);
                notesRU.Add(note);
                break;
            case 3:
                note = Instantiate(notePrefab, new Vector3(4.0f, -2.0f, 0f), Quaternion.identity);
                note.transform.localScale = new Vector3(maxSize, maxSize, maxSize);
                notesRD.Add(note);
                break;
            default:
                break;

        }
    }
}