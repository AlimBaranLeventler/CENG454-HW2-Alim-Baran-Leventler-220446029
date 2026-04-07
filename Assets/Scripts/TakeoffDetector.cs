using UnityEngine;

public class TakeoffDetector : MonoBehaviour
{
    [SerializeField] private FlightExamManager examManager;
    [SerializeField] private float takeoffHeight = 2f;

    private bool takeoffMarked = false;

    void Update()
    {
        if (!takeoffMarked && transform.position.y > takeoffHeight)
        {
            takeoffMarked = true;

            if (examManager != null)
            {
                examManager.MarkTakeoff();
            }
        }
    }
}