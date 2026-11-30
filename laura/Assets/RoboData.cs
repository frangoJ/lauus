using UnityEngine;

[CreateAssetMenu(fileName = "NovoRobo", menuName = "RobotWar/RoboData")]
public class RoboData : ScriptableObject
{
    [Header("Identificação")]
    public string nomeRobo;
    [TextArea] public string descricao;

    [Header("Prefab e Materiais")]
    public RoboController prefabRobo; // Arraste o Prefab completo do robô aqui
    public Material materialPrimario;
    public Material materialSecundario;

    [Header("Atributos de Movimentação e Física")]
    [Range(3f, 15f)] public float velocidadeBase = 7f;
    [Range(0.5f, 5f)] public float massa = 1.5f;
    [Range(0.7f, 1.5f)] public float escala = 1f;

    [Header("Atributos de Empurrão")]
    [Range(5f, 30f)] public float forcaEmpurraoBase = 15f;
    [Range(1.5f, 6f)] public float alcanceEmpurrao = 3.5f;
    [Range(0.5f, 5f)] public float tempoRecargaEmpurrao = 2f;
}