using UnityEngine;

public class FollowTarget : MonoBehaviour
{   

    public Transform target; // The target to follow
    public Transform lookTarget; // The target to look at
    public Transform handTarget;
    private Transform lookSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        ResetLookSource();
    }

    // Update is called once per frame
    void Update()
    {
        if (lookTarget != null && lookSource != null)
        {
            lookTarget.position = lookSource.position;
        }

        if (handTarget != null && target != null)
        {
            handTarget.position =
                Vector3.Lerp(
                    handTarget.position,
                    target.position,
                    Time.deltaTime * 3f
                );
        }
    }

    public void SetLookSource(Transform source)
    {
        lookSource = source != null ? source : target;
    }

    public void SetTarget(Transform source)
    {
        target = source;
        ResetLookSource();
    }

    public void ResetLookSource()
    {
        lookSource = target;
    }
}
