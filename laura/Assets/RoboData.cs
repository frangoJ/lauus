using UnityEngine;

[CreateAssetMenu(fileName = "NovoRobo", menuName = "GuerraDeRobos/RoboData")]
public class RoboData : ScriptableObject
{
    [Header("Identificação")]
    public string nomeRobo;
    public GameObject prefabVisual; // Modelo 3D ou malha do robô

    [Header("Aparência")]
    public Material materialPrimario;
    public Material materialSecundario;

    [Header("Atributos Base (Balanceamento)")]
    public float escala = 1f;
    public float massa = 1.5f;
    public float velocidadeBase = 8f;
    public float forcaEmpurraoBase = 15f;
    public float alcanceEmpurrao = 3.5f;
    public float tempoRecargaEmpurrao = 2.5f;
}