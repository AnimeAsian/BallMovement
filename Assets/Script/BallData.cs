using UnityEngine;

[CreateAssetMenu(fileName = "BallData", menuName = "Cricket/Ball Data")]
public class BallData : ScriptableObject
{
    [Header("Common")]
    public float ballSpeed = 20f;
    public float arcHeight = 2f;

    [Header("Swing")]
    public float swingStrength = 20f;
    public int swingDirection = 1; // -1 or +1

    [Header("Spin")]
    public float spinAngle = 20f;
    public int spinDirection = 1; // -1 or +1
}
