using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    [SerializeField] private GameObject flagObject;

    private int totalCoins;

    private void Awake()
    {
        instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        totalCoins = GameObject.FindGameObjectsWithTag("Coin").Length;

        if (flagObject != null)
        {
            flagObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void CollectCoin()
    {
        totalCoins--;

        if (totalCoins == 0)
        {
            SpawnFlag();
        }
    }
    public void SpawnFlag()
    {
        if (flagObject != null)
        {
            flagObject.SetActive(true);
        }
    }
}
