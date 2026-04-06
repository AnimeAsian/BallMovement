using UnityEngine;
using UnityEngine.UI;

public class BowlingControlMeter : MonoBehaviour
{
    [Header("Meter UI")]
    [Tooltip("The full-height container RectTransform of the meter bar.")]
    [SerializeField] private RectTransform meterContainer;

    [Tooltip("The moving indicator knob RectTransform.")]
    [SerializeField] private RectTransform indicator;

    [Tooltip("Image component of the meter fill (for zone color feedback).")]
    [SerializeField] private Image indicatorImage;

    [Tooltip("The gradient bar Image — assign a vertical gradient sprite.")]
    [SerializeField] private Image meterBarImage;

    [Header("Meter Settings")]
    [Tooltip("How fast the indicator oscillates up and down.")]
    [Range(0.3f, 5f)] public float oscillationSpeed = 1.5f;

    [Header("Result Display")]
    [SerializeField] private Text  resultLabel;
    [SerializeField] private Image resultFlash;

    [Header("Colors")]
    [SerializeField] private Color colorRed    = new Color(0.85f, 0.18f, 0.18f);
    [SerializeField] private Color colorYellow = new Color(0.95f, 0.78f, 0.12f);
    [SerializeField] private Color colorGreen  = new Color(0.22f, 0.80f, 0.32f);
    [SerializeField] private Color colorBlue   = new Color(0.22f, 0.56f, 1.00f);

    public float CurrentPower { get; private set; }

    public float RawPosition  { get; private set; }

    public bool IsRunning     { get; private set; }
    public bool HasResult     { get; private set; }

    private float _time;
    private float _flashTimer;

    private void Start()
    {
        StartMeter();
    }

    private void Update()
    {
        if (!IsRunning) return;

        _time       += Time.deltaTime * oscillationSpeed;
        RawPosition  = (Mathf.Sin(_time * Mathf.PI) + 1f) * 0.5f; // 0..1

        UpdateIndicatorPosition();
        UpdateIndicatorColor();

        if (_flashTimer > 0f)
        {
            _flashTimer -= Time.deltaTime;
            if (resultFlash != null)
            {
                Color c = resultFlash.color;
                c.a = Mathf.Clamp01(_flashTimer / 0.3f);
                resultFlash.color = c;
            }
        }
    }

    public void StartMeter()
    {
        IsRunning  = true;
        HasResult  = false;
        _time      = -Mathf.PI * 0.5f;
    }

    public float Stop()
    {
        if (!IsRunning) return CurrentPower;

        IsRunning  = false;
        HasResult  = true;

        CurrentPower = 1f - Mathf.Abs(RawPosition - 0.5f) * 2f;
        CurrentPower = Mathf.Clamp01(CurrentPower);

        UpdateResultLabel();
        TriggerFlash();

        return CurrentPower;
    }

    public void Reset()
    {
        HasResult = false;
        StartMeter();
        if (resultLabel != null) resultLabel.text = "";
    }

    private void UpdateIndicatorPosition()
    {
        if (meterContainer == null || indicator == null) return;

        float height   = meterContainer.rect.height;
        float halfH    = height * 0.5f;

        float targetY  = Mathf.Lerp(-halfH, halfH, RawPosition);
        indicator.anchoredPosition = new Vector2(0f, targetY);
    }

    private void UpdateIndicatorColor()
    {
        if (indicatorImage == null) return;
        indicatorImage.color = GetZoneColor(RawPosition);
    }

    private Color GetZoneColor(float pos)
    {
        float distFromCenter = Mathf.Abs(pos - 0.5f) * 2f;

        if      (distFromCenter < 0.15f) return colorBlue;
        else if (distFromCenter < 0.40f) return colorGreen;
        else if (distFromCenter < 0.70f) return colorYellow;
        else                             return colorRed;
    }

    private void UpdateResultLabel()
    {
        if (resultLabel == null) return;

        int     pct   = Mathf.RoundToInt(CurrentPower * 100f);
        string  grade;
        Color   col;

        if      (pct >= 90) { grade = "MAX EFFECT";    col = colorBlue;   }
        else if (pct >= 65) { grade = "STRONG";         col = colorGreen;  }
        else if (pct >= 35) { grade = "MODERATE";       col = colorYellow; }
        else                { grade = "WEAK";            col = colorRed;    }

        resultLabel.text  = $"{pct}%\n{grade}";
        resultLabel.color = col;
    }

    private void TriggerFlash()
    {
        if (resultFlash == null) return;
        Color c = GetZoneColor(RawPosition);
        c.a = 0.45f;
        resultFlash.color = c;
        _flashTimer = 0.3f;
    }
}
