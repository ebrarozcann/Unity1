using UnityEngine;

public class EggCollectibles : MonoBehaviour, iCollectible
{
    public void Collect()
    {
       GameManager.Instance.OnEggCollected();
       Destroy(gameObject);
    }
}