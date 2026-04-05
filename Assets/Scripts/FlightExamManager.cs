using UnityEngine;
using TMPro;

public class FlightExamManager : MonoBehaviour
{
    [SerializeField] private TMP_Text statusText;

    void Start()
    {
        if (statusText != null)
        {
            statusText.text = "Safe Zone";
        }
    }

    public void EnterDangerZone()
    {
        if (statusText != null)
        {
            statusText.text = "Entered a Dangerous Zone!";
        }
    }

    public void ExitDangerZone()
    {
        if (statusText != null)
        {
            statusText.text = "Safe Zone";
        }
    }
}
