using UnityEngine;

public class Coin : MonoBehaviour
{
    private bool isCollected = false;
    [SerializeField] private AudioClip coinClip;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCollected) return;

        if (collision.CompareTag("Player"))
        {
            AudioSource.PlayClipAtPoint(coinClip, transform.position);
            isCollected = true;
            LevelManager.instance.CollectCoin();
            Destroy(gameObject);
        }
    }
}
