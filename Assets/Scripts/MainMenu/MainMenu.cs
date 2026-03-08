using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public Button playButton;
    public Button settingsButton;
    public Button creditsButton;
    private Button selectedButton;
    private void Start()
    {
        GameObject.Find("GameManagement").GetComponent<GameManagement>().previousScene = "MainMenu";
        playButton.onClick.AddListener(PlayButtonClicked);
        settingsButton.onClick.AddListener(SettingsButtonClicked);
        creditsButton.onClick.AddListener(CreditsButtonClicked);
        selectedButton = playButton; // 초기 선택 버튼 설정
        selectedButton.Select();
    }
    private void Update()
    {
        HandleKeyboardInput();
    }
    private void HandleKeyboardInput()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            GameObject.Find("GameManagement").GetComponent<AudioManager>().PlayEffect();
            SelectNextButton();
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            GameObject.Find("GameManagement").GetComponent<AudioManager>().PlayEffect();
            SelectPreviousButton();
        }
        else if (Input.GetKeyDown(KeyCode.Return))
        {
            PerformSelectedButtonAction();
        }
    }
    private void SelectNextButton()
    {
        // 버튼 순환 선택
        if (selectedButton == playButton)
        {
            selectedButton = settingsButton;
        }
        else if (selectedButton == settingsButton)
        {
            selectedButton = creditsButton;
        }
        else
        {
            selectedButton = playButton;
        }

        selectedButton.Select();
    }

    private void SelectPreviousButton()
    {
        // 버튼 역순환 선택
        if (selectedButton == playButton)
        {
            selectedButton = creditsButton;
        }
        else if (selectedButton == settingsButton)
        {
            selectedButton = playButton;
        }
        else
        {
            selectedButton = settingsButton;
        }

        selectedButton.Select();
    }
    private void PerformSelectedButtonAction()
    {
        selectedButton.onClick.Invoke();
    }

    private void PlayButtonClicked()
    {
        GameObject.Find("GameManagement").GetComponent<AudioManager>().PlayEffect();
        SceneManager.LoadScene("MusicSelect");
    }

    private void SettingsButtonClicked()
    {
        GameObject.Find("GameManagement").GetComponent<AudioManager>().PlayEffect();
        SceneManager.LoadScene("Setting");
        // 여기에 설정 화면으로 전환하는 코드를 추가하세요.
    }

    private void CreditsButtonClicked()
    {
        GameObject.Find("GameManagement").GetComponent<AudioManager>().PlayEffect();
        SceneManager.LoadScene("Credit");
        // 여기에 크레딧 화면으로 전환하는 코드를 추가하세요.
    }
}