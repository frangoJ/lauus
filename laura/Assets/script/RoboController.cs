using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class RoboController : MonoBehaviour
{
    [Header("Configuração")]
    public int playerIndex = 1;
    public RoboData dadosRobo;
    public LayerMask layerInimigo;
    public Transform minhaCamera;

    [Header("Bônus por Moeda")]
    public float bonusVelocidadePorMoeda = 0.6f;
    public float bonusForcaPorMoeda = 1.5f;

    private Rigidbody rb;
    private ControlesRobos inputActions;
    private Vector2 inputMovimento;
    private int moedasColetadas = 0;
    private float timerRecarga;
    private bool inicializado = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        inputActions = new ControlesRobos();
    }

    private void Start()
    {
        if (!inicializado && dadosRobo != null)
        {
            Inicializar(playerIndex, dadosRobo, false);
        }
    }

    public void Inicializar(int index, RoboData dados, bool usarCorSecundaria)
    {
        playerIndex = index;
        dadosRobo = dados;
        inicializado = true;

        AplicarDadosDoRobo(usarCorSecundaria);
        timerRecarga = dadosRobo.tempoRecargaEmpurrao;
        ConfigurarInputs();
    }

    private void AplicarDadosDoRobo(bool usarCorSecundaria)
    {
        transform.localScale = Vector3.one * dadosRobo.escala;
        rb.mass = dadosRobo.massa;

        Material matEscolhido = (usarCorSecundaria && dadosRobo.materialSecundario != null)
            ? dadosRobo.materialSecundario
            : dadosRobo.materialPrimario;

        if (matEscolhido != null)
        {
            foreach (var renderer in GetComponentsInChildren<Renderer>())
            {
                Material[] mats = new Material[renderer.sharedMaterials.Length];
                for (int i = 0; i < mats.Length; i++) mats[i] = matEscolhido;
                renderer.sharedMaterials = mats;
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
        inputActions?.Dispose();
    }

    private void Update()
    {
        if (!inicializado) return;

        if (timerRecarga < dadosRobo.tempoRecargaEmpurrao)
        {
            timerRecarga += Time.deltaTime;
            float progresso = Mathf.Clamp01(timerRecarga / dadosRobo.tempoRecargaEmpurrao);
            GameManager.Instance?.NotificarCooldown(playerIndex, progresso);
        }
    }

    private void FixedUpdate()
    {
        if (!inicializado) return;

        // Movimentação sempre relativa à orientação da câmera do respectivo jogador
        Vector3 frenteCam = minhaCamera != null ? minhaCamera.forward : Vector3.forward;
        Vector3 direitaCam = minhaCamera != null ? minhaCamera.right : Vector3.right;
        frenteCam.y = 0f;
        direitaCam.y = 0f;

        Vector3 direcao = (frenteCam.normalized * inputMovimento.y + direitaCam.normalized * inputMovimento.x).normalized;

        if (direcao.magnitude >= 0.1f)
        {
            Quaternion rotacaoAlvo = Quaternion.LookRotation(direcao);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, rotacaoAlvo, 15f * Time.fixedDeltaTime));

            float velAtual = dadosRobo.velocidadeBase + (moedasColetadas * bonusVelocidadePorMoeda);
            Vector3 movimento = direcao * velAtual;
            rb.linearVelocity = new Vector3(movimento.x, rb.linearVelocity.y, movimento.z);
        }
    }

    private void TentarEmpurrar()
    {
        if (!inicializado || timerRecarga < dadosRobo.tempoRecargaEmpurrao) return;

        timerRecarga = 0f;
        GameManager.Instance?.NotificarCooldown(playerIndex, 0f);

        float alcance = dadosRobo.alcanceEmpurrao > 0 ? dadosRobo.alcanceEmpurrao : 4f;
        Collider[] atingidos = Physics.OverlapSphere(transform.position, alcance, layerInimigo);

        foreach (Collider col in atingidos)
        {
            if (col.transform.root == transform.root) continue;

            Rigidbody rbInimigo = col.GetComponentInParent<Rigidbody>();
            if (rbInimigo != null)
            {
                float distancia = Vector3.Distance(transform.position, rbInimigo.position);
                float fatorProximidade = Mathf.Clamp(1f - (distancia / alcance), 0.25f, 1f);

                float forcaBase = dadosRobo.forcaEmpurraoBase > 0 ? dadosRobo.forcaEmpurraoBase : 15f;
                float forcaTotal = (forcaBase + (moedasColetadas * bonusForcaPorMoeda)) * fatorProximidade;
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        float alcance = (dadosRobo != null && dadosRobo.alcanceEmpurrao > 0) ? dadosRobo.alcanceEmpurrao : 4f;
        Gizmos.DrawWireSphere(transform.position, alcance);
    }
}