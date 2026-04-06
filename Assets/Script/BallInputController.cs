using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BallInputController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BallController ballController;
    [SerializeField] private BallData ballData;
    [SerializeField] private BowlingControlMeter meter;

    [Header("Max Values")]
    [SerializeField] private float maxSwingForce = 15f;
    [SerializeField] private float maxSpinAngle = 40f;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference bowlAction;
    [SerializeField] private InputActionReference resetAction;
    [SerializeField] private InputActionReference directionAction;

    [SerializeField] private InputActionReference swingModeAction;
    [SerializeField] private InputActionReference spinModeAction;

    [Header("UI")]
    [SerializeField] private Text modeLabel;

    private int lastDirection = 1;

    private void OnEnable()
    {
        Enable(bowlAction, OnBowl);
        Enable(resetAction, OnReset);

        if (directionAction != null)
            directionAction.action.Enable();
        
        Enable(swingModeAction, OnSwingMode);
        Enable(spinModeAction, OnSpinMode);

        if (ballController != null)
            ballController.onDeliveryComplete.AddListener(OnBallComplete);
    }

    private void OnDisable()
    {
        Disable(bowlAction, OnBowl);
        Disable(resetAction, OnReset);

        if (directionAction != null)
            directionAction.action.Disable();

        if (ballController != null)
            ballController.onDeliveryComplete.RemoveListener(OnBallComplete);
    }

    private void Update()
    {
        HandleDirection();
    }

    public void UI_Bowl()
    {
        if (ballController == null || meter == null) return;
        if (!meter.IsRunning) return;

        float power = meter.Stop();
        ApplyPower(power);

        if (ballController.Phase == BallController.DeliveryPhase.Idle ||
            ballController.Phase == BallController.DeliveryPhase.Done)
        {
            ballController.Deliver();
        }
    }

    public void UI_Reset()
    {
        ballController?.ResetBall();
        meter?.Reset();
    }

    public void UI_SetSwingMode()
    {
        ballController.mode = BallController.BallMode.Swing;
        Debug.Log("Mode: SWING");
    }

    public void UI_SetSpinMode()
    {
        ballController.mode = BallController.BallMode.Spin;
        Debug.Log("Mode: SPIN");
    }

    public void UI_SetLeft()
    {
        lastDirection = -1;

        if (ballData != null)
        {
            ballData.swingDirection = -1;
            ballData.spinDirection  = -1;
        }

        Debug.Log("Direction: LEFT");
    }

    public void UI_SetRight()
    {
        lastDirection = 1;

        if (ballData != null)
        {
            ballData.swingDirection = 1;
            ballData.spinDirection  = 1;
        }

        Debug.Log("Direction: RIGHT");
    }

    private void HandleDirection()
    {
        if (directionAction == null || ballData == null) return;

        float value = directionAction.action.ReadValue<float>();

        if (value > 0.1f) lastDirection = 1;
        else if (value < -0.1f) lastDirection = -1;

        ballData.swingDirection = lastDirection;
        ballData.spinDirection = lastDirection;
    }

    private void OnBowl(InputAction.CallbackContext ctx)
    {
        if (ballController == null || meter == null) return;
        if (!meter.IsRunning) return;

        float power = meter.Stop();
        ApplyPower(power);

        if (ballController.Phase == BallController.DeliveryPhase.Idle ||
            ballController.Phase == BallController.DeliveryPhase.Done)
        {
            ballController.Deliver();
        }
    }

    private void OnSwingMode(InputAction.CallbackContext ctx)
    {
        ballController.mode = BallController.BallMode.Swing;
        Debug.Log("Mode: SWING");
    }

    private void OnSpinMode(InputAction.CallbackContext ctx)
    {
        ballController.mode = BallController.BallMode.Spin;
        Debug.Log("Mode: SPIN");
    }

    private void OnReset(InputAction.CallbackContext ctx)
    {
        ballController?.ResetBall();
        meter?.Reset();
    }

    private void OnBallComplete()
    {
        meter?.Reset();
    }

    private void ApplyPower(float power)
    {
        float multiplier;

        if (power < 0.3f) multiplier = 0f;
        else if (power < 0.6f) multiplier = 0.4f;
        else if (power < 0.85f) multiplier = 0.7f;
        else multiplier = 1f;

        ballData.swingStrength = maxSwingForce * multiplier;
        ballData.spinAngle = maxSpinAngle * multiplier;
    }

    private static void Enable(InputActionReference r, System.Action<InputAction.CallbackContext> cb)
    {
        if (r == null) return;
        r.action.Enable();
        r.action.performed += cb;
    }

    private static void Disable(InputActionReference r, System.Action<InputAction.CallbackContext> cb)
    {
        if (r == null) return;
        r.action.performed -= cb;
        r.action.Disable();
    }
}