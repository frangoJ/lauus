using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Configuração do Spawn")]
    public GameObject prefabMoeda;
    public float intervaloSpawn = 3f;
    public int maxMoedasNaArena = 10;

    [Header("Área da Arena")]
    public Vector2 limitesArenaXZ = new Vector2(8f, 8f);
    public float alturaSpawn = 1f;

    private float timer;

    private void Update()
    {
        if (prefabMoeda == null) return;

        timer += Time.deltaTime;
        if (timer >= intervaloSpawn)
        {
            timer = 0f;
            if (GameObject.FindGameObjectsWithTag("Moeda").Length < maxMoedasNaArena)
            {
                SpawnarMoeda();
            }
        }
    }

    private void SpawnarMoeda()
    {
        float x = Random.Range(-limitesArenaXZ.x, limitesArenaXZ.x);
        float z = Random.Range(-limitesArenaXZ.y, limitesArenaXZ.y);
        Vector3 pos = new Vector3(transform.position.x + x, alturaSpawn, transform.position.z + z);

        Instantiate(prefabMoeda, pos, prefabMoeda.transform.rotation);
    }
}