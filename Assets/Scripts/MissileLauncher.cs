using UnityEngine;

public class MissileLauncher : MonoBehaviour
{
    [SerializeField] private GameObject missilePrefab;
    [SerializeField] private Transform launchPoint;

    private GameObject activeMissile;

    public GameObject Launch(Transform target)
    {
        if (missilePrefab == null || launchPoint == null || target == null)
        {
            Debug.LogWarning("Missile launch failed: missing prefab, launch point, or target.");
            return null;
        }

        activeMissile = Instantiate(missilePrefab, launchPoint.position, launchPoint.rotation);

        MissileHoming homing = activeMissile.GetComponent<MissileHoming>();

        if (homing == null)
        {
            homing = activeMissile.GetComponentInChildren<MissileHoming>();
        }

        if (homing != null)
        {
            homing.SetTarget(target);
            Debug.Log("Missile target assigned successfully.");
        }
        else
        {
            Debug.LogWarning("MissileHoming component not found on spawned missile.");
        }

        return activeMissile;
    }

    public void DestroyActiveMissile()
    {
        if (activeMissile != null)
        {
            Destroy(activeMissile);
            activeMissile = null;
        }
    }

    public bool HasActiveMissile()
    {
        return activeMissile != null;
    }
}