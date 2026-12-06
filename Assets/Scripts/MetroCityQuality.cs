using UnityEngine;

public class MetroCityQuality : MonoBehaviour
{
    void Awake()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
        // Conservative defaults for 4–6 GB Android devices.
        if (SystemInfo.systemMemorySize <= 5000)
        {
            QualitySettings.SetQualityLevel(1, true);
            Application.targetFrameRate = 30;
        }
        else QualitySettings.SetQualityLevel(2, true);
    }
}
