using UnityEngine;
using UnityEngine.Events;

public class MetroCityMission : MonoBehaviour
{
    public string missionTitle = "Reach the checkpoint";
    public UnityEvent onMissionComplete;
    bool completed;
    void OnTriggerEnter(Collider other)
    {
        if (completed || !other.CompareTag("Player")) return;
        completed = true;
        Debug.Log("MISSION COMPLETE: " + missionTitle);
        onMissionComplete?.Invoke();
    }
}
