using UnityEngine;

public class MissileHoming : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 18f;
    [SerializeField] private float turnSpeed = 3f;
    [SerializeField] private float stopDistance = 2f;

    private Transform target;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        Debug.Log("Target set for missile: " + newTarget.name);
    }

    void Update()
    {
        if (target == null) return;

        Vector3 targetPosition = target.position + target.forward * 2f;
        Vector3 direction = targetPosition - transform.position;

        float distance = direction.magnitude;

        if (distance < stopDistance)
        {
            return;
        }

        direction.Normalize();

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime
        );

        transform.position += transform.forward * moveSpeed * Time.deltaTime;
    }
}