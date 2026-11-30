using UnityEngine;
using TMPro;

public class SelecaoController : MonoBehaviour
{
    [Header("Textos Jogador 1")]
    public TextMeshProUGUI nomeRoboP1Text;
    public TextMeshProUGUI atributosP1Text;
    public TextMeshProUGUI statusP1Text;

    [Header("Textos Jogador 2")]
    public TextMeshProUGUI nomeRoboP2Text;
    public TextMeshProUGUI atributosP2Text;
    public TextMeshProUGUI statusP2Text;

    private int indexP1 = 0;
    private int indexP2 = 1;
    private bool p1Confirmado = false;
    private bool p2Confirmado = false;

    private void Start()
    {
        if (GameManager.Instance.robosDisponiveis.Length <= 1) indexP2 = 0;
        AtualizarUI();
    }

    public void MudarRoboP1(int direcao)
    {
        if (p1Confirmado) return;
        int total = GameManager.Instance.robosDisponiveis.Length;
        indexP1 = (indexP1 + direcao + total) % total;
        AtualizarUI();
    }

    public void MudarRoboP2(int direcao)
    {
        if (p2Confirmado) return;
        int total = GameManager.Instance.robosDisponiveis.Length;
        indexP2 = (indexP2 + direcao + total) % total;
        AtualizarUI();
    }

    public void ConfirmarP1()
    {
        p1Confirmado = !p1Confirmado;
        AtualizarUI();
        VerificarInicio();
    }

    public void ConfirmarP2()
    {
        p2Confirmado = !p2Confirmado;
        AtualizarUI();
        VerificarInicio();
    }

    private void AtualizarUI()
    {
        var robos = GameManager.Instance.robosDisponiveis;
        RoboData r1 = robos[indexP1];
        RoboData r2 = robos[indexP2];

        bool mesmaEscolha = (indexP1 == indexP2);

        // 1. Nomes (se o campo nomeRobo estiver vazio no asset, puxa o nome do arquivo)
        nomeRoboP1Text.text = string.IsNullOrEmpty(r1.nomeRobo) ? r1.name : r1.nomeRobo;
        string nomeP2 = string.IsNullOrEmpty(r2.nomeRobo) ? r2.name : r2.nomeRobo;
        nomeRoboP2Text.text = mesmaEscolha ? $"{nomeP2}\n<size=60%><color=#00FFFF>(Cor 2)</color></size>" : nomeP2;

        // 2. Atributos (puxados direto do RoboData)
        atributosP1Text.text = $"Velocidade: {r1.velocidadeBase}\n" +
                               $"Força: {r1.forcaEmpurraoBase}\n" +
                               $"Tamanho: {r1.escala}x\n" +
                               $"Massa: {r1.massa}\n" +
                               $"Recarga: {r1.tempoRecargaEmpurrao}s";

        atributosP2Text.text = $"Velocidade: {r2.velocidadeBase}\n" +
                               $"Força: {r2.forcaEmpurraoBase}\n" +
                               $"Tamanho: {r2.escala}x\n" +
                               $"Massa: {r2.massa}\n" +
                               $"Recarga: {r2.tempoRecargaEmpurrao}s";

        // 3. Status
        statusP1Text.text = p1Confirmado ? "<color=#00FF00>PRONTO!</color>" : "Escolhendo...";
        statusP2Text.text = p2Confirmado ? "<color=#00FF00>PRONTO!</color>" : "Escolhendo...";
    }

    private void VerificarInicio()
    {
        if (p1Confirmado && p2Confirmado)
        {
            var robos = GameManager.Instance.robosDisponiveis;
            GameManager.Instance.IniciarPartida(robos[indexP1], robos[indexP2]);
        }
    }
}