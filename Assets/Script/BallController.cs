using UnityEngine;
using UnityEngine.Events;

public class BallController : MonoBehaviour
{
    public enum DeliveryPhase { Idle, Air, Ground, Done }
    public DeliveryPhase Phase { get; private set; } = DeliveryPhase.Idle;

    public enum BallMode { Swing, Spin }
    public BallMode mode;

    [Header("References")]
    [SerializeField] private BallData data;
    [SerializeField] private Transform bowlerRelease;
    [SerializeField] private Transform bounceMarker;
    [SerializeField] private Transform batsmanTarget;

    [Header("Events")]
    public UnityEvent onDeliveryStart;
    public UnityEvent onBounce;
    public UnityEvent onDeliveryComplete;

    [SerializeField] private float autoResetDelay = 1.5f;
    [SerializeField] private float maxTravelDistance = 20f;
    private Vector3 _bouncePoint;

    private float _t;
    private bool _active;
    private int _swingDir;
    private int _spinDir;
    private float _spinTurnPerSecond;

    public Vector3 BouncePosition { get; private set; }
    public Vector3 VelocityAtBounce { get; private set; }
    public bool HasBounced { get; private set; }

    private Vector3 _airStart;
    private Vector3 _airEnd;
    private Vector3 _postBounceDir;
    private float _groundY;

    private BallMode _mode;
    private int _dir;

    private void Update()
    {
        if (!_active) return;

        switch (Phase)
        {
            case DeliveryPhase.Air: TickAir(); break;
            case DeliveryPhase.Ground: TickGround(); break;
        }
    }

    public void Deliver()
    {
        _mode = mode;
        _dir  = data.swingDirection;
        if (data == null || bowlerRelease == null || bounceMarker == null || batsmanTarget == null)
        {
            Debug.LogError("Missing references in BallController");
            return;
        }

        _airStart = bowlerRelease.position;
        _airEnd = bounceMarker.position;
        _groundY = _airEnd.y;

        _swingDir = data.swingDirection;
        _spinDir = data.spinDirection;

        transform.position = _airStart;
        _t = 0f;
        _active = true;
        Phase = DeliveryPhase.Air;

        onDeliveryStart?.Invoke();
    }

    public void ResetBall()
    {
        _active = false;
        Phase = DeliveryPhase.Idle;

        if (bowlerRelease != null)
            transform.position = bowlerRelease.position;
    }

    private void TickAir()
    {
        float segmentLength = Vector3.Distance(_airStart, _airEnd);
        _t += (data.ballSpeed / segmentLength) * Time.deltaTime;
        _t = Mathf.Clamp01(_t);

        Vector3 pos = Vector3.Lerp(_airStart, _airEnd, _t);

        pos.y += data.arcHeight * Mathf.Sin(_t * Mathf.PI);

        if (_mode == BallMode.Swing)
        {
            pos += transform.right * (data.swingStrength * _t * (1f - _t) * _dir);
        }

        transform.position = pos;

        if (_t >= 1f)
            TriggerBounce();
    }

    private void TriggerBounce()
    {
        transform.position = _airEnd;

        BouncePosition = _airEnd;
        HasBounced = true;

        Vector3 pA = SampleAir(0.97f);
        Vector3 incomingDir = (_airEnd - pA);
        incomingDir.y = 0f;

        _postBounceDir = incomingDir.normalized;
        _bouncePoint = transform.position;
        VelocityAtBounce = _postBounceDir * data.ballSpeed;

        if (_mode == BallMode.Spin)
        {
            _spinTurnPerSecond = data.spinAngle * _dir;
        }
        Phase = DeliveryPhase.Ground;
        onBounce?.Invoke();
    }

    private Vector3 SampleAir(float t)
    {
        Vector3 basePos = Vector3.Lerp(_airStart, _airEnd, t);

        basePos.y += data.arcHeight * Mathf.Sin(t * Mathf.PI);

        basePos += transform.right * (data.swingStrength * t * (1f - t) * _swingDir);

        return basePos;
    }

    private void TickGround()
    {
        if (_mode == BallMode.Spin)
        {
            float turn = _spinTurnPerSecond * Time.deltaTime;
            _postBounceDir = Quaternion.AngleAxis(turn, transform.up) * _postBounceDir;
        }

        transform.position += _postBounceDir * data.ballSpeed * Time.deltaTime;

        Vector3 pos = transform.position;
        pos.y = _groundY;
        transform.position = pos;

        float dist = Vector3.Distance(_bouncePoint, transform.position);

        if (dist > maxTravelDistance)
        {
            _active = false;
            Phase = DeliveryPhase.Done;
            onDeliveryComplete?.Invoke();

            Invoke(nameof(ResetBall), autoResetDelay);
        }
    }
}