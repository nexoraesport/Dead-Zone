using UnityEngine;

/// <summary>
/// Lightweight first-pass infected behavior for the hospital blockout.
/// Uses direct movement; production levels should use baked navigation for complex layouts.
/// </summary>
public sealed class InfectedPrototypeAI : MonoBehaviour
{
    private enum State { Idle, Investigate, Pursue }

    [Header("Perception")]
    [SerializeField] private float sightDistance = 9f;
    [SerializeField, Range(1f, 180f)] private float fieldOfView = 100f;
    [SerializeField] private float hearingMultiplier = 1f;
    [SerializeField] private LayerMask lineOfSightMask = ~0;

    [Header("Movement")]
    [SerializeField] private float patrolSpeed = 0.8f;
    [SerializeField] private float investigateSpeed = 1.25f;
    [SerializeField] private float pursueSpeed = 1.8f;
    [SerializeField] private float turnSpeed = 5f;
    [SerializeField] private Transform[] patrolPoints;

    private State state;
    private Transform player;
    private Vector3 investigatePoint;
    private int patrolIndex;

    private void OnEnable()
    {
        NoiseEmitter.NoiseEmitted += OnNoiseHeard;
    }

    private void OnDisable()
    {
        NoiseEmitter.NoiseEmitted -= OnNoiseHeard;
    }

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
            player = playerObject.transform;
    }

    private void Update()
    {
        if (CanSeePlayer())
        {
            state = State.Pursue;
        }
        else if (state == State.Pursue)
        {
            state = State.Investigate;
            if (player != null)
                investigatePoint = player.position;
        }

        switch (state)
        {
            case State.Pursue:
                if (player != null)
                    MoveTowards(player.position, pursueSpeed);
                break;

            case State.Investigate:
                MoveTowards(investigatePoint, investigateSpeed);
                if (Vector3.Distance(transform.position, investigatePoint) < 0.7f)
                    state = State.Idle;
                break;

            default:
                Patrol();
                break;
        }
    }

    private bool CanSeePlayer()
    {
        if (player == null)
            return false;

        Vector3 toPlayer = player.position - transform.position;
        float distance = toPlayer.magnitude;
        if (distance > sightDistance)
            return false;

        Vector3 direction = toPlayer.normalized;
        if (Vector3.Angle(transform.forward, direction) > fieldOfView * 0.5f)
            return false;

        if (Physics.Raycast(transform.position + Vector3.up * 1.2f, direction,
                out RaycastHit hit, sightDistance, lineOfSightMask, QueryTriggerInteraction.Ignore))
        {
            return hit.transform == player || hit.transform.IsChildOf(player);
        }

        return false;
    }

    private void OnNoiseHeard(Vector3 position, float radius)
    {
        float effectiveRadius = radius * hearingMultiplier;
        if (Vector3.Distance(transform.position, position) <= effectiveRadius && state != State.Pursue)
        {
            investigatePoint = position;
            state = State.Investigate;
        }
    }

    private void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0 || patrolPoints[patrolIndex] == null)
            return;

        Transform point = patrolPoints[patrolIndex];
        MoveTowards(point.position, patrolSpeed);
        if (Vector3.Distance(transform.position, point.position) < 0.5f)
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
    }

    private void MoveTowards(Vector3 destination, float speed)
    {
        Vector3 flat = destination - transform.position;
        flat.y = 0f;
        if (flat.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(flat.normalized);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        transform.position += transform.forward * speed * Time.deltaTime;
    }
}
