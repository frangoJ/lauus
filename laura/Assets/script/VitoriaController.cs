using UnityEngine;
using TMPro;

public class VitoriaController : MonoBehaviour
{
    public TextMeshProUGUI textoVencedor;
    public TextMeshProUGUI textoRoboUsado;

    private void Start()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        textoVencedor.text = $"JOGADOR {gm.VencedorPartida} VENCEU!";
        string nomeRobo = (gm.VencedorPartida == 1) ? gm.RoboJogador1.nomeRobo : gm.RoboJogador2.nomeRobo;
        textoRoboUsado.text = $"Robô Utilizado: {nomeRobo}";
    }

    public void BotaoVoltarSelecao()
    {
        GameManager.Instance?.VoltarParaSelecao();
    }
}