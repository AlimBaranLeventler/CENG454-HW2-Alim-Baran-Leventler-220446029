using UnityEngine;
using TMPro;

public class FlightExamManager : MonoBehaviour
{
    [SerializeField] private TMP_Text statusText;

    private bool hasTakenOff = false;
    private bool hasEnteredDangerZone = false;
    private bool threatCleared = false;
    private bool missionComplete = false;
    private bool missionFailed = false;

    void Start()
    {
        SetStatus("Safe Zone", Color.green);
    }

    public void MarkTakeoff()
    {
        hasTakenOff = true;
    }

    public void EnterDangerZone()
    {
        hasEnteredDangerZone = true;
        SetStatus("Entered a Dangerous Zone!", Color.red);
    }

    public void ExitDangerZone()
    {
        if (hasEnteredDangerZone)
        {
            threatCleared = true;
        }

        SetStatus("Threat Cleared - Proceed to Landing", Color.yellow);
    }

    public void FailMission()
    {
        missionFailed = true;
        missionComplete = false;

        SetStatus("Mission Failed!", Color.red);
    }

    public void CompleteMission()
    {
        if (CanLand())
        {
            missionComplete = true;
            SetStatus("Mission Complete!", Color.green);
        }
        else
        {
            SetStatus("Landing Not Allowed Yet", new Color(1f, 0.5f, 0f)); // turuncu
        }
    }

    public bool CanLand()
    {
        return hasTakenOff && hasEnteredDangerZone && threatCleared && !missionFailed;
    }

    private void SetStatus(string message, Color color)
    {
        if (statusText != null)
        {
            statusText.text = message;
            statusText.color = color;
        }
    }
    public bool IsMissionComplete()
    {
        return missionComplete;
    }
}
