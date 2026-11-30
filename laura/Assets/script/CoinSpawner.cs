using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject prefabMoeda;
    public float intervaloSpawn = 4f;
    public Vector2 limitesArenaXZ = new Vector2(8f, 8f); // Metade do tamanho da arena
    public float alturaSpawn = 1f;

    private void Start()
    {
        InvokeRepeating(nameof(SpawnarMoeda), 2f, intervaloSpawn);
    }

    private void SpawnarMoeda()
    {
        float x = Random.Range(-limitesArenaXZ.x, limitesArenaXZ.x);
        float z = Random.Range(-limitesArenaXZ.y, limitesArenaXZ.y);
        Vector3 pos = new Vector3(x, alturaSpawn, z);

        Instantiate(prefabMoeda, pos, Quaternion.identity);
    }
}