using TMPro;
using UnityEngine;

public class GraphicsSettings : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown qualityDropdown;

    private void Start()
    {
        int qualityId = 1;
        if (PlayerPrefs.HasKey("qualityId"))
        {
            qualityId = PlayerPrefs.GetInt("qualityId");
            SetQuality(qualityId);
            UpdateQualitySetting(qualityId);
        }
        else
        {
            UpdateQualitySetting(2);
            SetQuality(2);
        }
    }

    public void SetQuality(int qualityId)
    {
        PlayerPrefs.SetInt("qualityId", qualityId);
        QualitySettings.SetQualityLevel(qualityId);
    }

    private void UpdateQualitySetting(int qualityId)
    {
        qualityDropdown.value = qualityId;
    }

}
