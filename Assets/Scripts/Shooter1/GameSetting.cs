using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;


public class GameSetting : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] TMP_Dropdown resolutionDW;
    [SerializeField] TMP_Dropdown qualityDW, fpsDW;

    [SerializeField] Toggle fullScreenToggle;
    [SerializeField] Slider musicSlider, AmbientSlider;



private DataSetting dataSettings;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       LoadSetting();
        SetUIElements();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void SaveSetting()
    {
        string data = JsonUtility.ToJson(dataSettings);
        PlayerPrefs.SetString("SettingData", data);
    }
    private void LoadSetting()
    {
        if (PlayerPrefs.HasKey("SettingData") == true)
        {
            string data = PlayerPrefs.GetString("SettingData");
            dataSettings = JsonUtility.FromJson<DataSetting>(data);

        }
        else
        {
            dataSettings = new DataSetting();
            SetDefaultDataValues();
        }
    }

    void SetDefaultDataValues()
    {
        dataSettings.musicVolume = 1.0f;
        dataSettings.ambientVolume = 1.0f;
        dataSettings.fullscreen = true;
        dataSettings.quality = 1;
        dataSettings.fpscapped = 1;
        Resolution[] resolutions = Screen.resolutions;

        for (int i = 0; i < resolutions.Length; i++)
        {
            if (resolutions[i].width == Screen.currentResolution.width
                && resolutions[i].height == Screen.currentResolution.height)
            {

                dataSettings.resolution = i;
                break;
            }
        }

    }
    private void SetUIElements()
    {
       //Volume Sliders
        musicSlider.value = dataSettings.musicVolume;
        AmbientSlider.value = dataSettings.ambientVolume;

        //Toggle fullscreen
        fullScreenToggle.isOn = dataSettings.fullscreen;

        //Dropdowns
        fpsDW.value = dataSettings.fpscapped;
        Resolution[] optionsResolutions = Screen.resolutions;
        resolutionDW.ClearOptions();
        for (int i = 0; i < optionsResolutions.Length; i++)
        {

            string option = optionsResolutions[i].width.ToString() + "x" + optionsResolutions[i].height.ToString();
            TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData(option);
            resolutionDW.options.Add(optionData);
        }
        resolutionDW.value = dataSettings.resolution;

        qualityDW.ClearOptions();

        List<TMP_Dropdown.OptionData> optionsQuality = new List<TMP_Dropdown.OptionData>();

        for (int i = 0; i < QualitySettings.names.Length; i++)
        {

            optionsQuality.Add(new TMP_Dropdown.OptionData(QualitySettings.names[i]));

        }

        qualityDW.AddOptions(optionsQuality);
        qualityDW.value = dataSettings.quality;



    }

    public void AppplyButton()
    {
        //Music volume
        dataSettings.musicVolume = musicSlider.value;
        AudioManager.instance.SetMusicVolume(dataSettings.musicVolume);

        //ambient Volume
        dataSettings.ambientVolume = AmbientSlider.value;
        AudioManager.instance.SetSfxVolume(dataSettings.ambientVolume);

        //Toggles
        dataSettings.fullscreen = fullScreenToggle.isOn;
        Screen.fullScreen = dataSettings.fullscreen;

        //DropDowns
        dataSettings.fpscapped = fpsDW.value;
        switch (dataSettings.fpscapped)
        {
           case 0:

                Application.targetFrameRate = 30;
                break; 
            
           case 1:

                Application.targetFrameRate = 60;

                break;

           case 2:
                Application.targetFrameRate = 120;


                break;

           case 3:
                Application.targetFrameRate = 240;

                break;

           case 4:

                Application.targetFrameRate = -1;

                break;
        }
        dataSettings.quality = qualityDW.value;
        QualitySettings.SetQualityLevel(dataSettings.quality);


        dataSettings.resolution = resolutionDW.value;
        Resolution resolution = Screen.resolutions[dataSettings.resolution];
        Screen.SetResolution(resolution.width, resolution.height, dataSettings.fullscreen);
        SaveSetting();

    }

    public void BackButton()
    {


    }
}

public class DataSetting
{
    public float musicVolume;
    public float ambientVolume;
    public bool fullscreen;
    public int fpscapped;
    public int quality;
    public int resolution;



}
