using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class musicSelectScrollbarValueController : MonoBehaviour
{
    public Scrollbar scrollbar;
    public TextMeshProUGUI valueText;

    private void Start()
    {
        // 초기값 설정
        UpdateValueText();
    }

    public void UpdateValueText()
    {
        float noteSpeed = gameObject.GetComponent<MusicSelect>().noteSpeed;
        GameObject.Find("GameManagement").GetComponent<GameManagement>().updateConfig<float>("noteSpeed", noteSpeed);
        GameObject.Find("GameManagement").GetComponent<GameManagement>().noteSpeed = noteSpeed;
        // 스크롤바의 값을 1부터 20까지의 범위로 변환
        scrollbar.value = (noteSpeed - 1f) / 19f;
        // 소수점 첫째 자리까지의 값을 텍스트로 표시
        valueText.text = noteSpeed.ToString("F1")+"X";
    }
}
