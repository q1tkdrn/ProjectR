using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingScrollbarValueController : MonoBehaviour
{
    public Scrollbar masterVolumescrollbar;
    public Scrollbar musicVolumescrollbar;
    public Scrollbar effectVolumescrollbar;
    public Scrollbar noteSpeedscrollbar;
    public TextMeshProUGUI masterVolumeValue;
    public TextMeshProUGUI musicVolumeValue;
    public TextMeshProUGUI effectVolumeValue;
    public TextMeshProUGUI noteSpeedVolumeValue;

    private void Start()
    {
        UpdateValueText();
    }

    public void UpdateValueText()
    {
        float value;
        value = gameObject.GetComponent<SettingMenu>().masterVol;
        masterVolumescrollbar.value = value / (100f - 0f);
        masterVolumeValue.text = ((int)value).ToString();

        value = gameObject.GetComponent<SettingMenu>().musicVol;
        musicVolumescrollbar.value = value / (100f - 0f);
        musicVolumeValue.text = ((int)value).ToString();

        value = gameObject.GetComponent<SettingMenu>().effevtVol;
        effectVolumescrollbar.value = value / (100f - 0f);
        effectVolumeValue.text = ((int)value).ToString();

        value = gameObject.GetComponent<SettingMenu>().noteSpeed;
        noteSpeedscrollbar.value = (value - 1f) / (20f - 1f);
        noteSpeedVolumeValue.text = value.ToString("F1") + "X";
    }
    public void saveSetting() {
        float value;
        value = gameObject.GetComponent<SettingMenu>().masterVol;
        GameObject.Find("GameManagement").GetComponent<GameManagement>().masterVol = value;
        GameObject.Find("GameManagement").GetComponent<GameManagement>().updateConfig<float>("masterVol", value);

        value = gameObject.GetComponent<SettingMenu>().musicVol;
        GameObject.Find("GameManagement").GetComponent<GameManagement>().musicVol = value;
        GameObject.Find("GameManagement").GetComponent<GameManagement>().updateConfig<float>("musicVol", value);

        value = gameObject.GetComponent<SettingMenu>().effevtVol;
        GameObject.Find("GameManagement").GetComponent<GameManagement>().effevtVol = value;
        GameObject.Find("GameManagement").GetComponent<GameManagement>().updateConfig<float>("effectVol", value);

        value = gameObject.GetComponent<SettingMenu>().noteSpeed;
        GameObject.Find("GameManagement").GetComponent<GameManagement>().noteSpeed = value;
        GameObject.Find("GameManagement").GetComponent<GameManagement>().updateConfig<float>("noteSpeed", value);

        GameObject.Find("GameManagement").GetComponent<AudioManager>().setVolume();
        GameObject.Find("GameManagement").GetComponent<GameManagement>().dataManager.saveFile("game.json");
    }
}
