using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class RoboController : MonoBehaviour
{
    [Header("Configuração")]
    public int playerIndex = 1; // 1 ou 2
    public RoboData dadosRobo;
    public Transform pontoSpawnVisual;
    public LayerMask layerInimigo;

    [Header("Bônus por Moeda")]
    public float bonusVelocidadePorMoeda = 0.6f;
    public float bonusForcaPorMoeda = 1.5f;

    private Rigidbody rb;
    private ControlesRobos inputActions;
    private Vector2 inputMovimento;
    private int moedasColetadas = 0;
    private float timerRecarga;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        inputActions = new ControlesRobos();
    }

    private void Start()
    {
        // Puxa o ScriptableObject selecionado no GameManager
        if (GameManager.Instance != null)
        {
            dadosRobo = (playerIndex == 1) ? GameManager.Instance.RoboJogador1 : GameManager.Instance.RoboJogador2;
        }

        AplicarDadosDoRobo();
        timerRecarga = dadosRobo.tempoRecargaEmpurrao; // Começa pronto para usar
        ConfigurarInputs();
    }

    private void AplicarDadosDoRobo()
    {
        transform.localScale = Vector3.one * dadosRobo.escala;
        rb.mass = dadosRobo.massa;

        if (dadosRobo.prefabVisual != null && pontoSpawnVisual != null)
        {
            GameObject visual = Instantiate(dadosRobo.prefabVisual, pontoSpawnVisual);
            Material matEscolhido = (playerIndex == 2 && GameManager.Instance != null && GameManager.Instance.UsarCorSecundariaP2)
                ? dadosRobo.materialSecundario
                : dadosRobo.materialPrimario;

            foreach (var renderer in visual.GetComponentsInChildren<Renderer>())
            {
                renderer.material = matEscolhido;
            }
        }
    }

    private void ConfigurarInputs()
    {
        if (playerIndex == 1)
        {
            inputActions.Jogador1.Enable();
            inputActions.Jogador1.Mover.performed += ctx => inputMovimento = ctx.ReadValue<Vector2>();
            inputActions.Jogador1.Mover.canceled += ctx => inputMovimento = Vector2.zero;
            inputActions.Jogador1.Empurrar.performed += ctx => TentarEmpurrar();
        }
        else
        {
            inputActions.Jogador2.Enable();
            inputActions.Jogador2.Mover.performed += ctx => inputMovimento = ctx.ReadValue<Vector2>();
            inputActions.Jogador2.Mover.canceled += ctx => inputMovimento = Vector2.zero;
            inputActions.Jogador2.Empurrar.performed += ctx => TentarEmpurrar();
        }
    }

    private void OnDestroy()
    {
        inputActions.Dispose();
    }

    private void Update()
    {
        // Atualiza Cooldown e notifica a GUI (Observer)
        if (timerRecarga < dadosRobo.tempoRecargaEmpurrao)
        {
            timerRecarga += Time.deltaTime;
            float progresso = Mathf.Clamp01(timerRecarga / dadosRobo.tempoRecargaEmpurrao);
            GameManager.Instance?.NotificarCooldown(playerIndex, progresso);
        }
    }

    private void FixedUpdate()
    {
        Vector3 direcao = new Vector3(inputMovimento.x, 0f, inputMovimento.y).normalized;

        if (direcao.magnitude >= 0.1f)
        {
            // Rotaciona suavemente para a direção do movimento
            Quaternion rotacaoAlvo = Quaternion.LookRotation(direcao);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, rotacaoAlvo, 15f * Time.fixedDeltaTime));

            // Move o robô mantendo a gravidade (eixo Y)
            float velAtual = dadosRobo.velocidadeBase + (moedasColetadas * bonusVelocidadePorMoeda);
            Vector3 movimento = direcao * velAtual;
            rb.linearVelocity = new Vector3(movimento.x, rb.linearVelocity.y, movimento.z);
        }
    }

    private void TentarEmpurrar()
    {
        if (timerRecarga < dadosRobo.tempoRecargaEmpurrao) return;

        // Reseta o cooldown
        timerRecarga = 0f;
        GameManager.Instance?.NotificarCooldown(playerIndex, 0f);

        // Detecta inimigos no alcance
        Collider[] atingidos = Physics.OverlapSphere(transform.position, dadosRobo.alcanceEmpurrao, layerInimigo);

        foreach (Collider col in atingidos)
        {
            if (col.gameObject == gameObject) continue; // Ignora a si mesmo

            Rigidbody rbInimigo = col.GetComponent<Rigidbody>();
            if (rbInimigo != null)
            {
                float distancia = Vector3.Distance(transform.position, col.transform.position);
                // Fator de proximidade: 1.0 quando colado, próximo de 0.2 no limite do alcance
                float fatorProximidade = Mathf.Clamp(1f - (distancia / dadosRobo.alcanceEmpurrao), 0.2f, 1f);

                float forcaTotal = (dadosRobo.forcaEmpurraoBase + (moedasColetadas * bonusForcaPorMoeda)) * fatorProximidade;

                // Vetor em arco: para frente (direção que o atacante olha) + para cima
                Vector3 direcaoArco = (transform.forward + Vector3.up * 0.65f).normalized;

                rbInimigo.AddForce(direcaoArco * forcaTotal, ForceMode.Impulse);
            }
        }
    }

    public void ColetarMoeda()
    {
        moedasColetadas++;
        GameManager.Instance?.NotificarMoedas(playerIndex, moedasColetadas);
    }
}