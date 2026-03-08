using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class gmaeResult : MonoBehaviour
{
    public float score;
    public float maxCombo;
    public float perfect;
    public float great;
    public float good;
    public float well;
    public float bad;
    public float miss;
    public float rate;
    public TMP_Text scoreText;
    public TMP_Text maxComboText;
    public TMP_Text perfectText;
    public TMP_Text greatText;
    public TMP_Text goodText;
    public TMP_Text badText;
    public TMP_Text missText;
    public TMP_Text rateText;
    public TMP_Text gradeText;
    GameManagement gameManager;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManagement").GetComponent<GameManagement>();
        score = gameManager.score;
        maxCombo = gameManager.maxCombo;
        perfect = gameManager.perfect;
        great = gameManager.great;
        good = gameManager.good;
        bad = gameManager.bad;
        miss = gameManager.miss;
        rate = gameManager.rate;
        if(score > gameManager.selectedMusic.topScore) gameManager.selectedMusic.topScore = score;
        if(maxCombo > gameManager.selectedMusic.maxCombo) gameManager.selectedMusic.maxCombo = maxCombo;
        if(rate > gameManager.selectedMusic.topRate) gameManager.selectedMusic.topRate = rate;
        gameManager.updateSongSave();
        updateText();
        gameManager.updateScore(0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f);
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Return)) {
            SceneManager.LoadScene("MusicSelect");
        }
        if(Input.GetKeyDown(KeyCode.LeftControl)) {
            SceneManager.LoadScene("InGame");
        }
    }
    void updateText() {
        scoreText.text = score.ToString("F0");
        maxComboText.text = maxCombo.ToString("F0");
        perfectText.text = perfect.ToString("F0");
        greatText.text = great.ToString("F0");
        goodText.text = good.ToString("F0");
        badText.text = bad.ToString("F0");
        missText.text = miss.ToString("F0");
        rateText.text = rate.ToString("F2") + "%";
        setGrade();
        
    }
    void setGrade() {
        if(rate >= 95f) {
            gradeText.text = "<color=#E5E560>S</color>";
        } else if(rate >= 90f) {
            gradeText.text = "<color=#FF1600>A</color>";
        } else if(rate >= 85f) {
            gradeText.text = "<color=#FF8100>B</color>";
        } else if(rate >= 80f) {
            gradeText.text = "<color=#00FF07>C</color>";
        } else if(rate >= 75f) {
            gradeText.text = "<color=#242073>D</color>";
        } else {
            gradeText.text = "<color=#AAAAB0>E</color>";
        }
    }
}
