using UnityEngine;

public class EggCollectibles : MonoBehaviour, iCollectible
{
    public void Collect()
    {
       GameManager.Instance.OnEggCollected();
       CameraShake.Instance.ShakeCamera(0.5f, 0.5f);
       Destroy(gameObject);
    }
}