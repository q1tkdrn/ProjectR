using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System;
using TMPro;

public class GameManagement : MonoBehaviour
{
    public List<Music> musicsList = new List<Music>();
    // Start is called before the first frame update
    

    public List<string> luKeys;
    public List<string> ldKeys;
    public List<string> ruKeys;
    public List<string> rdKeys;
    public Music selectedMusic;
    public float noteSpeed;
    public float maxSize = 10.0f;
    public float minSize = 0.0f; // 최소 크기 감지용 변수
    public float lineSize = 3.0f;
    public float adjustTiming;
    public float masterVol;
    public float musicVol;
    public float effevtVol;
    public float score;
    public float maxCombo;
    public float combo;
    public float perfect;
    public float great;
    public float good;
    public float bad;
    public float rate;
    public float miss;
    public String previousScene;
    public JsonReader jsonReader = new JsonReader();
    public DataManager dataManager = new DataManager();
    public TMP_Text loading;
    bool isLoad = false;
    private void Start()
    {
        loading.text = "Roading...";
        DontDestroyOnLoad(gameObject);
        setting();
    }
    private void Update()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        if (Input.anyKeyDown)
        {
            if (isLoad)
            {
                SceneManager.LoadScene("MainMenu");
                isLoad = false;
            }
        }
    }
    public void setting() {
        if(!File.Exists(Application.persistentDataPath + "/game.json")) {
            string newJson = "{\n\t\"luKeys\": [\"1\", \"2\", \"3\", \"4\", \"5\", \"6\", \"7\", \"q\", \"w\", \"e\", \"r\", \"t\", \"y\"],\n\t\"ldKeys\": [\"a\", \"s\", \"d\", \"f\", \"g\", \"h\", \"z\", \"x\", \"c\", \"v\", \"b\"],\n\t\"ruKeys\": [\"8\", \"9\", \"0\", \"-\", \"=\", \"u\", \"i\", \"o\", \"p\", \"[\", \"]\"],\n\t\"rdKeys\": [\"j\", \"k\", \"l\", \";\", \"'\", \"n\", \"m\", \",\", \".\", \"/\"],\n\t\"masterVol\": 100,\n\t\"musicVol\": 100,\n\t\"effectVol\": 100,\n\t\"noteSpeed\": 20,\n\t\"maxSize\": 10,\n\t\"minSize\": 0,\n\t\"lineSize\": 3,\n\t\"adjustTiming\": 0\n}";
            dataManager.createFile("game.json", newJson);
        }
        loadSong();
        dataManager.loadFile("game.json");
        luKeys = dataManager.getList<string>("luKeys");
        ldKeys = dataManager.getList<string>("ldKeys");
        ruKeys = dataManager.getList<string>("ruKeys");
        rdKeys = dataManager.getList<string>("rdKeys");
        masterVol = dataManager.getValue<float>("masterVol");
        musicVol = dataManager.getValue<float>("musicVol");
        effevtVol = dataManager.getValue<float>("effectVol");
        noteSpeed = dataManager.getValue<float>("noteSpeed");
        maxSize = dataManager.getValue<float>("maxSize");
        minSize = dataManager.getValue<float>("minSize");
        lineSize = dataManager.getValue<float>("lineSize");
        adjustTiming = dataManager.getValue<float>("adjustTiming");
        isLoad = true;
        loading.text = "PRESS ANY KEY TO START";
    }

    public void updateScore(float newScore, float newCombo, float newMaxCombo, float newPerfect, float newGreat, float newGood, float newBad, float newMiss, float newRate) {
        score = newScore;
        combo = newCombo;
        maxCombo = newMaxCombo;
        perfect = newPerfect;
        great = newGreat;
        good = newGood;
        bad = newBad;
        miss = newMiss;
        rate = newRate;
    }


    public void updateConfig<T>(string name, T newValue)
    {
        dataManager.UpdateValue<T>(name, newValue);
        dataManager.saveFile("game.json");
    }
    public void loadSong()
    {
        JsonReader jsonReader1 = new JsonReader();
        jsonReader1.loadFile("songList");
        musicsList.Clear();
        string[] folders = jsonReader1.getList<string>("list").ToArray();
        foreach (string song in folders)
        {
            string folder = "Music/" + song;
            JsonReader jsonReader = new JsonReader();
            AudioClip audioClip = Resources.Load<AudioClip>(folder + "/Music");
            Texture texture = Resources.Load<Texture>(folder + "/AlbumArt");
            Music music = new Music();
            jsonReader.loadFile(folder + "/music");
            List<double> normal_notes = jsonReader.getList<double>("normalNotes");
            music.name = jsonReader.getValue<string>("name");
            music.composer = jsonReader.getValue<string>("composer");
            music.normal_notes = normal_notes;
            music.song = audioClip;
            music.album = texture;
            music.noteNumber = normal_notes.Count;
            music.bpm = jsonReader.getValue<float>("bpm");
            DataManager dataManager = new DataManager();
            if (!Directory.Exists(Application.persistentDataPath + "/music")) Directory.CreateDirectory(Application.persistentDataPath + "/music");
            if(dataManager.loadFile("music/" + music.name + "/save.json")) {
                music.topScore = dataManager.getValue<float>("topScore");
                music.maxCombo = dataManager.getValue<float>("maxCombo");
                music.topRate = dataManager.getValue<float>("topRate");
            } else {
                string newJson = "{\n\t\"topScore\": 0,\n\t\"maxCombo\": 0,\n\t\"topRate\": 0\n}";
                if (!Directory.Exists(Application.persistentDataPath + "/music/" + music.name)) Directory.CreateDirectory(Application.persistentDataPath + "/music/" + music.name);
                dataManager.createFile("music/" + music.name + "/save.json", newJson);
                dataManager.loadFile("music/" + music.name + "/save.json");
                music.topScore = dataManager.getValue<float>("topScore");
                music.maxCombo = dataManager.getValue<float>("maxCombo");
                music.topRate = dataManager.getValue<float>("topRate");
            }
            musicsList.Add(music);
        }
    }
    public void updateSongSave() {
        DataManager dm = new DataManager();
        dm.loadFile("music/" + selectedMusic.name + "/save.json");
        dm.UpdateValue<float>("topScore", selectedMusic.topScore);
        dm.UpdateValue<float>("maxCombo", selectedMusic.maxCombo);
        dm.UpdateValue<float>("topRate", selectedMusic.topRate);
        dm.saveFile("music/" + selectedMusic.name + "/save.json");
    }
    string ConvertPath(string fullPath)
    {
        const string resourcesPath = "Assets/Resources/";

        if (fullPath.StartsWith(resourcesPath))
        {
            fullPath = fullPath.Substring(resourcesPath.Length);
        }
        if (fullPath.EndsWith(".meta"))
        {
            return fullPath.Substring(0, fullPath.Length - 5); // ".meta"의 길이가 5이므로 뒤에서 5글자 제거
        }
        else
        {
            return fullPath; // 변환할 필요가 없는 경우 그대로 반환
        }
    }
}
