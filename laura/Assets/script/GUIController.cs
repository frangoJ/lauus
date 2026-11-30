using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GUIController : MonoBehaviour
{
    [Header("Barras de Cooldown (Image Type = Filled)")]
    public Image barraCooldownP1;
    public Image barraCooldownP2;

    [Header("Textos de Status")]
    public TextMeshProUGUI textoRoundsP1;
    public TextMeshProUGUI textoRoundsP2;
    public TextMeshProUGUI textoMoedasP1;
    public TextMeshProUGUI textoMoedasP2;

    private void OnEnable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnCooldownAtualizado += AtualizarBarra;
        GameManager.Instance.OnPlacarAtualizado += AtualizarPlacar;
        GameManager.Instance.OnMoedasAtualizadas += AtualizarMoedas;
    }

    private void OnDisable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnCooldownAtualizado -= AtualizarBarra;
        GameManager.Instance.OnPlacarAtualizado -= AtualizarPlacar;
        GameManager.Instance.OnMoedasAtualizadas -= AtualizarMoedas;
    }

    private void Start()
    {
        if (GameManager.Instance != null)
            AtualizarPlacar(GameManager.Instance.RoundsP1, GameManager.Instance.RoundsP2);
    }

    private void AtualizarBarra(int playerIndex, float valor)
    {
        if (playerIndex == 1) barraCooldownP1.fillAmount = valor;
        else barraCooldownP2.fillAmount = valor;
    }

    private void AtualizarPlacar(int p1, int p2)
    {
        textoRoundsP1.text = $"Rounds P1: {p1}";
        textoRoundsP2.text = $"Rounds P2: {p2}";
    }

    private void AtualizarMoedas(int playerIndex, int qtd)
    {
        if (playerIndex == 1) textoMoedasP1.text = $"Moedas: {qtd}";
        else textoMoedasP2.text = $"Moedas: {qtd}";
    }
}   