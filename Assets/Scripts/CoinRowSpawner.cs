using UnityEngine;

public class CoinRowSpawner : MonoBehaviour
{
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private int rows = 5;
    [SerializeField] private int columns = 7;
    [SerializeField] private float spacing = 1.2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    

    for (int r = 0; r < rows; r++)
    {
        Vector3 rowStart = transform.position + new Vector3(0f, r * spacing, 0f); 
        SpawnRow(columns, rowStart);
    }
    }

    void SpawnRow(int count, Vector3 start)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 pos = start + new Vector3(i * spacing, 0f, 0f);
            Instantiate(coinPrefab, pos,Quaternion.identity, transform);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
