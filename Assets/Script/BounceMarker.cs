using UnityEngine;

public class BounceMarker : MonoBehaviour
{
    [SerializeField] private BallController swingController;
    [SerializeField] private GameObject bounceDecalPrefab;
    [SerializeField] private float decalLifetime = 5f;

    private void Awake()
    {
        if (swingController == null) return;
        swingController.onDeliveryStart.AddListener(() => { });
        swingController.onBounce.AddListener(OnBounce);
    }

    private void OnBounce()
    {
        if (swingController == null) return;
        Vector3 pos = swingController.BouncePosition;

        if (bounceDecalPrefab != null)
        {
            var decal = Instantiate(bounceDecalPrefab, pos, Quaternion.identity);
            if (decalLifetime > 0f) Destroy(decal, decalLifetime);
        }
    }

    private void OnDrawGizmos()
    {
        if (swingController == null || !swingController.HasBounced) return;
        Gizmos.color = new Color(1f, 0.55f, 0.24f);
        Vector3 o = swingController.BouncePosition;
        Vector3 d = swingController.VelocityAtBounce.normalized;
        Gizmos.DrawSphere(o, 0.12f);
        Gizmos.DrawRay(o, d * 2.5f);
    }
}