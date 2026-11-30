using UnityEngine;

public class ArenaManager : MonoBehaviour
{
    [Header("Pontos de Spawn na Arena")]
    public Transform spawnP1;
    public Transform spawnP2;

    [Header("Câmeras Split-Screen")]
    public CameraSeguidora cameraP1;
    public CameraSeguidora cameraP2;

    [Header("Fallback (Caso dê Play direto na Gameplay)")]
    public RoboData roboTesteP1;
    public RoboData roboTesteP2;

    private void Start()
    {
        RoboData dadosP1 = roboTesteP1;
        RoboData dadosP2 = roboTesteP2;
        bool corSecundariaP2 = false;

        if (GameManager.Instance != null && GameManager.Instance.RoboJogador1 != null)
        {
            dadosP1 = GameManager.Instance.RoboJogador1;
            dadosP2 = GameManager.Instance.RoboJogador2;
            corSecundariaP2 = GameManager.Instance.UsarCorSecundariaP2;
        }

        // Instancia o Prefab próprio do Robô 1 e vincula a câmera dele
        RoboController p1 = Instantiate(dadosP1.prefabRobo, spawnP1.position, spawnP1.rotation);
        p1.minhaCamera = cameraP1 != null ? cameraP1.transform : null;
        p1.Inicializar(1, dadosP1, false);
        if (cameraP1 != null) cameraP1.alvo = p1.transform;

        // Instancia o Prefab próprio do Robô 2 e vincula a câmera dele
        RoboController p2 = Instantiate(dadosP2.prefabRobo, spawnP2.position, spawnP2.rotation);
        p2.minhaCamera = cameraP2 != null ? cameraP2.transform : null;
        p2.Inicializar(2, dadosP2, corSecundariaP2);
        if (cameraP2 != null) cameraP2.alvo = p2.transform;
    }
}