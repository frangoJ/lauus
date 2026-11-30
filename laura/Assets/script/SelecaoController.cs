using UnityEngine;
using TMPro;

public class SelecaoController : MonoBehaviour
{
    public TextMeshProUGUI nomeRoboP1Text;
    public TextMeshProUGUI nomeRoboP2Text;
    public TextMeshProUGUI statusP1Text;
    public TextMeshProUGUI statusP2Text;

    private int indexP1 = 0;
    private int indexP2 = 0;
    private bool p1Confirmado = false;
    private bool p2Confirmado = false;

    private void Start() => AtualizarUI();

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
        nomeRoboP1Text.text = robos[indexP1].nomeRobo;
        nomeRoboP2Text.text = robos[indexP2].nomeRobo;

        statusP1Text.text = p1Confirmado ? "PRONTO!" : "Escolhendo...";
        statusP2Text.text = p2Confirmado ? "PRONTO!" : "Escolhendo...";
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