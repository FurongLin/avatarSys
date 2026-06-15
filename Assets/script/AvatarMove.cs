using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AvatarMove : MonoBehaviour
{
    [Header("Targets")]
    public Transform[] targets;

    [Header("Player")]
    public Transform player;
    public Transform returnLookTarget;

    [Header("Avatar")]
    public Transform handBone;
    public FollowTarget followTarget;

    [Header("Settings")]
    public float interactDistance = 1f;
    public float returnDistance = 1f;

    private NavMeshAgent agent;

    private Transform currentTarget;
    private Transform carriedObject;

    private bool isHolding = false;
    private readonly HashSet<Transform> completedTargets = new HashSet<Transform>();

    private enum AgentState
    {
        GoingToObject,
        ReturningToPlayer,
        Finished
    }

    private AgentState state = AgentState.GoingToObject;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (agent == null)
        {
            Debug.LogError("AvatarMove requires a NavMeshAgent.");
            enabled = false;
            return;
        }

        if (followTarget == null)
            followTarget = FindFirstObjectByType<FollowTarget>();

        SelectNextTarget();
    }

    void Update()
    {
        switch (state)
        {
            case AgentState.GoingToObject:
                GoToObject();
                break;

            case AgentState.ReturningToPlayer:
                ReturnToPlayer();
                break;

            case AgentState.Finished:
                break;
        }
    }

    Transform FindNearestTarget()
    {
        if (targets == null || targets.Length == 0)
            return null;

        float minDistance = Mathf.Infinity;
        Transform nearest = null;

        foreach (Transform target in targets)
        {
            if (target == null || completedTargets.Contains(target))
                continue;

            if (!TryGetPosition(target, out Vector3 targetPosition))
                continue;

            float distance =
                GetFlatDistance(
                    transform.position,
                    targetPosition);

            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = target;
            }
        }

        return nearest;
    }

    void GoToObject()
    {
        if (currentTarget == null)
        {
            SelectNextTarget();
            return;
        }

        if (!TryGetPosition(currentTarget, out Vector3 targetPosition))
        {
            currentTarget = null;
            SelectNextTarget();
            return;
        }

        float distance =
            GetFlatDistance(
                transform.position,
                targetPosition);

        if (distance > interactDistance)
        {
            SetDestination(targetPosition);
        }
        else
        {
            StopMoving();

            if (!isHolding)
            {
                GrabObject();
            }
        }
    }

    void ReturnToPlayer()
    {
        if (player == null)
            return;

        Vector3 playerFront =
            player.position -
            player.forward * 0.8f;

        float distance =
            GetFlatDistance(
                transform.position,
                playerFront);

        if (distance > returnDistance)
        {
            SetDestination(playerFront);
        }
        else
        {
            StopMoving();

            DropObject();
        }
    }

    void GrabObject()
    {
        if (currentTarget == null || handBone == null)
            return;

        carriedObject = currentTarget;

        if (followTarget != null)
        {
            followTarget.SetTarget(carriedObject);
            followTarget.SetLookSource(GetReturnLookTarget());
        }

        carriedObject.SetParent(handBone);

        carriedObject.localPosition = Vector3.zero;

        currentTarget = null;

        isHolding = true;
        state = AgentState.ReturningToPlayer;

        Debug.Log("Grabbed");
    }

    void DropObject()
    {
        if (carriedObject != null)
        {
            carriedObject.SetParent(null);

            completedTargets.Add(carriedObject);
            carriedObject = null;
        }

        isHolding = false;

        SelectNextTarget();
    }

    void SelectNextTarget()
    {
        currentTarget = FindNearestTarget();

        if (currentTarget != null)
        {
            if (followTarget != null)
                followTarget.SetTarget(currentTarget);

            Debug.Log("Next Target Found");

            state = AgentState.GoingToObject;
        }
        else
        {
            if (followTarget != null)
                followTarget.ResetLookSource();

            Debug.Log("All Tasks Complete");

            state = AgentState.Finished;
        }
    }

    Transform GetReturnLookTarget()
    {
        return returnLookTarget != null ? returnLookTarget : player;
    }

    void SetDestination(Vector3 destination)
    {
        if (!agent.isOnNavMesh)
            return;

        agent.isStopped = false;
        agent.SetDestination(destination);
    }

    void StopMoving()
    {
        if (!agent.isOnNavMesh)
            return;

        agent.ResetPath();
        agent.isStopped = true;
    }

    bool TryGetPosition(Transform target, out Vector3 position)
    {
        position = default;

        if (target == null)
            return false;

        try
        {
            position = target.position;
            return true;
        }
        catch (MissingReferenceException)
        {
            return false;
        }
    }

    float GetFlatDistance(
        Vector3 from,
        Vector3 to)
    {
        from.y = 0f;
        to.y = 0f;

        return Vector3.Distance(from, to);
    }
}
