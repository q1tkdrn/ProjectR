using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MusicSelect : MonoBehaviour
{
    public string targetSceneName = "MainMenu";
    GameManagement gameManager;
    public Music[] musicList;
    public Music selectedMusic;
    public Music previousMusic;
    public Music continuousMusic;
    public RawImage center;
    public RawImage previous;
    public RawImage continous;
    public TextMeshProUGUI SongName;
    public TextMeshProUGUI Grade;
    public TextMeshProUGUI Score;
    public TextMeshProUGUI Info;
    public Scrollbar scrollbar;
    private bool isSelectLineUp = true;
    public float noteSpeed;

    void Start()
    {
        gameManager = GameObject.Find("GameManagement").GetComponent<GameManagement>();
        noteSpeed = gameManager.noteSpeed;
        gameObject.GetComponent<musicSelectScrollbarValueController>().UpdateValueText();
        musicList = gameManager.musicsList.ToArray();
        selectedMusic = musicList[0];
        setSelectWindow();
        Color newColor = center.color;
        newColor.a = 0.8f;
        center.color = newColor;
    }

    void Update()
    {
        // Escape 키를 눌렀을 때
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // 특정 씬으로 전환
            SwitchScene(targetSceneName);
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (isSelectLineUp)
            {
                GameObject.Find("GameManagement").GetComponent<AudioManager>().PlayEffect();
                selectedMusic = getPreviousMusic(selectedMusic);
                setSelectWindow();
            }
            else
            {
                if (noteSpeed * 10f >= 11f)
                {
                    noteSpeed = (noteSpeed * 10f - 1f) / 10f;
                    gameObject.GetComponent<musicSelectScrollbarValueController>().UpdateValueText();
                }
            }
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (isSelectLineUp)
            {
                GameObject.Find("GameManagement").GetComponent<AudioManager>().PlayEffect();
                selectedMusic = getNextMusic(selectedMusic);
                setSelectWindow();
            }
            else
            {
                if (noteSpeed * 10f < 200f)
                {
                    noteSpeed = (noteSpeed * 10f + 1f) / 10f;
                    gameObject.GetComponent<musicSelectScrollbarValueController>().UpdateValueText();
                }
            }
        }
        if (Input.GetKey(KeyCode.LeftShift))
        {
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                if (!isSelectLineUp)
                {
                    if (noteSpeed * 10f >= 11f)
                    {
                        noteSpeed = (noteSpeed * 10f - 1f) / 10f;
                        gameObject.GetComponent<musicSelectScrollbarValueController>().UpdateValueText();
                    }
                }
            }
            if (Input.GetKey(KeyCode.RightArrow))
            {
                if (!isSelectLineUp)
                {
                    if (noteSpeed * 10f < 200f)
                    {
                        noteSpeed = (noteSpeed * 10f + 1f) / 10f;
                        gameObject.GetComponent<musicSelectScrollbarValueController>().UpdateValueText();
                    }
                }
            }
        }
        if (Input.GetKeyDown(KeyCode.Return))
        {
            GameObject.Find("GameManagement").GetComponent<AudioManager>().PlayEffect();
            SceneManager.LoadScene("InGame");
        }
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            GameObject.Find("GameManagement").GetComponent<AudioManager>().PlayEffect();
            isSelectLineUp = !isSelectLineUp;
            if (isSelectLineUp)
            {
                scrollbar.OnDeselect(null);
                Color newColor = center.color;
                newColor.a = 0.8f;
                center.color = newColor;
            }
            else
            {
                scrollbar.OnSelect(null);
                Color newColor = center.color;
                newColor.a = 1.0f;
                center.color = newColor;
            }
        }
        if (Input.GetKeyDown(KeyCode.F10)) {
            gameManager.previousScene = "MusicSelect";
            SceneManager.LoadScene("Setting");
        }
    }
    void setSelectWindow()
    {
        Debug.Log(selectedMusic.name);
        continuousMusic = getNextMusic(selectedMusic);
        previousMusic = getPreviousMusic(selectedMusic);
        center.texture = selectedMusic.album;
        previous.texture = previousMusic.album;
        continous.texture = continuousMusic.album;
        GameObject.Find("GameManagement").GetComponent<GameManagement>().selectedMusic = selectedMusic;
        SongName.text = selectedMusic.name ;
        Info.text = "곡 정보\n작곡: "+ selectedMusic.composer + "\nBPM: " + selectedMusic.bpm + "\n곡 길이:" + 
        (int) selectedMusic.song.length/60 + "분" + (int)selectedMusic.song.length % 60 + "초";
        if (selectedMusic.topRate > 0)
        {
            if (selectedMusic.topRate >= 95f)
            {
                Grade.text = "<color=#E5E560>S</color>";
            }
            else if (selectedMusic.topRate >= 90f)
            {
                Grade.text = "<color=#FF1600>A</color>";
            }
            else if (selectedMusic.topRate >= 85f)
            {
                Grade.text = "<color=#FF8100>B</color>";
            }
            else if (selectedMusic.topRate >= 80f)
            {
                Grade.text = "<color=#00FF07>C</color>";
            }
            else if (selectedMusic.topRate >= 75f)
            {
                Grade.text = "<color=#242073>D</color>";
            }
            else
            {
                Grade.text = "<color=#AAAAB0>E</color>";
            }
        } else {
            Grade.text = "<color=#FFFFFF>-</color>";
        }
        Score.text = "TopScore          "+ selectedMusic.topScore.ToString("F0") + "\nMaxCombo       " + 
        selectedMusic.maxCombo + "\nTopRate            " + selectedMusic.topRate.ToString("F1") + "%";
    }

    void SwitchScene(string sceneName)
    {
        // 현재 씬 언로드 후 타겟 씬 로드
        SceneManager.LoadScene(sceneName);
    }
    Music getNextMusic(Music currentMusic)
    {
        int currentIndex = System.Array.IndexOf(musicList, currentMusic);
        int nextIndex = (currentIndex + 1) % musicList.Length; // 순환하도록 처리

        return musicList[nextIndex];
    }

    Music getPreviousMusic(Music currentMusic)
    {
        int currentIndex = System.Array.IndexOf(musicList, currentMusic);
        int previousIndex = (currentIndex - 1 + musicList.Length) % musicList.Length; // 순환하도록 처리

        return musicList[previousIndex];
    }
}