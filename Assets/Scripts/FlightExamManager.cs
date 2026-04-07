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
        if (statusText != null)
        {
            statusText.text = "Safe Zone";
        }
    }

    public void MarkTakeoff()
    {
        hasTakenOff = true;
    }

    public void EnterDangerZone()
    {
        hasEnteredDangerZone = true;

        if (statusText != null)
        {
            statusText.text = "Entered a Dangerous Zone!";
        }
    }

    public void ExitDangerZone()
    {
        if (hasEnteredDangerZone)
        {
            threatCleared = true;
        }

        if (statusText != null)
        {
            statusText.text = "Threat Cleared - Proceed to Landing";
        }
    }

    public void FailMission()
    {
        missionFailed = true;
        missionComplete = false;

        if (statusText != null)
        {
            statusText.text = "Mission Failed!";
        }
    }

    public void CompleteMission()
    {
        if (CanLand())
        {
            missionComplete = true;

            if (statusText != null)
            {
                statusText.text = "Mission Complete!";
            }
        }
        else
        {
            if (statusText != null)
            {
                statusText.text = "Landing Not Allowed Yet";
            }
        }
    }

    public bool CanLand()
    {
        return hasTakenOff && hasEnteredDangerZone && threatCleared && !missionFailed;
    }

    public bool IsMissionFailed()
    {
        return missionFailed;
    }
}