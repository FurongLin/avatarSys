using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations.Rigging;

public class AvatarMove : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform target;
    public Animator animator;

    public Transform rightHandTarget;
    public TwoBoneIKConstraint rightArmIK;
    public Transform rightHand;

    public Transform player;

    public float grabDistance = 0.3f;
    public float interactDistance = 1.5f;
    public float ikSpeed = 3.0f;
    public float playerForwardDistance = 3.0f;
    public float lookAtItemDistance = 5.0f;

    private bool isGrabbed = false;

    void Start()
    {
        agent.autoBraking = true;
        rightArmIK.weight = 0f;
    }

    void Update()
    {
        if (target == null)
            return;

        if (isGrabbed)
        {
            ReturnToPlayer();
        }
        else
        {
            float distance = GetFlatDistance(
                transform.position,
                target.position
            );

            if (distance > interactDistance)
            {
                MoveToTarget();
            }
            else
            {
                ReachAndGrab();
            }
        }

        UpdateAnimation();
    }

    void MoveToTarget()
    {
        agent.isStopped = false;
        agent.SetDestination(target.position);

        rightArmIK.weight = Mathf.Lerp(
            rightArmIK.weight,
            0f,
            Time.deltaTime * ikSpeed
        );
    }

    void ReachAndGrab()
    {
        agent.isStopped = true;

        rightHandTarget.position = Vector3.Lerp(
            rightHandTarget.position,
            target.position,
            Time.deltaTime * ikSpeed
        );

        rightArmIK.weight = Mathf.Lerp(
            rightArmIK.weight,
            1f,
            Time.deltaTime * ikSpeed
        );

        float handDistance = Vector3.Distance(
            rightHand.position,
            target.position
        );

        if (handDistance < grabDistance)
        {
            GrabItem();
        }
    }

    void GrabItem()
    {
        isGrabbed = true;

        target.SetParent(rightHand, true);

        Debug.Log("Item grabbed");
    }

    void ReturnToPlayer()
    {
        agent.isStopped = false;

        Vector3 returnPosition =
            player.position +
            player.forward * playerForwardDistance;

        agent.SetDestination(returnPosition);
    }

    void UpdateAnimation()
    {
        animator.SetFloat(
            "Speed",
            agent.velocity.magnitude
        );
    }

    float GetFlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0;
        b.y = 0;

        return Vector3.Distance(a, b);
    }
}