    using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Catálogo de Robôs")]
    public RoboData[] robosDisponiveis;

    // Estado da Partida
    public RoboData RoboJogador1 { get; private set; }
    public RoboData RoboJogador2 { get; private set; }
    public bool UsarCorSecundariaP2 { get; private set; }

    public int RoundsP1 { get; private set; }
    public int RoundsP2 { get; private set; }
    public int VencedorPartida { get; private set; } // 1 ou 2

    // Padrão Observer (Eventos para a GUI e Gameplay)
    public event Action<int, int> OnPlacarAtualizado;
    public event Action<int, float> OnCooldownAtualizado; // (playerIndex, progresso 0..1)
    public event Action<int, int> OnMoedasAtualizadas;    // (playerIndex, totalMoedas)

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        // Se iniciou pela cena _Boot, vai direto para a Seleção
        if (SceneManager.GetActiveScene().name == "_Boot")
        {
            SceneManager.LoadScene("SelecaoRobos");
        }
    }

    public void IniciarPartida(RoboData p1, RoboData p2)
    {
        RoboJogador1 = p1;
        RoboJogador2 = p2;
        UsarCorSecundariaP2 = (p1 == p2); // Regra da cor secundária

        RoundsP1 = 0;
        RoundsP2 = 0;

        CarregarCenasDeJogo();
    }

    private void CarregarCenasDeJogo()
    {
        SceneManager.LoadScene("Gameplay");
        // Carrega a interface de forma aditiva em cena separada
        SceneManager.LoadScene("GUI", LoadSceneMode.Additive);
    }

    public void RegistrarQueda(int jogadorQueCaiu)
    {
        if (jogadorQueCaiu == 1) RoundsP2++;
        else RoundsP1++;

        OnPlacarAtualizado?.Invoke(RoundsP1, RoundsP2);

        // Melhor de 3 (quem fizer 2 pontos vence)
        if (RoundsP1 >= 2 || RoundsP2 >= 2)
        {
            VencedorPartida = (RoundsP1 >= 2) ? 1 : 2;
            SceneManager.LoadScene("Vitoria"); // Descarrega Gameplay e GUI automaticamente
        }
        else
        {
            // Reinicia o round
            CarregarCenasDeJogo();
        }
    }

    // Métodos disparadores para o Observer
    public void NotificarCooldown(int playerIndex, float razao) => OnCooldownAtualizado?.Invoke(playerIndex, razao);
    public void NotificarMoedas(int playerIndex, int qtd) => OnMoedasAtualizadas?.Invoke(playerIndex, qtd);

    public void VoltarParaSelecao()
    {
        SceneManager.LoadScene("SelecaoRobos");
    }
}