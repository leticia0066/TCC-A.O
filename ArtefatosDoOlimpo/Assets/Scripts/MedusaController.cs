
using System.Collections;
using UnityEngine;
using DragonBones;

public class MedusaController : MonoBehaviour
{
    [Header("Jogador")]
    public UnityEngine.Transform player;

    [Header("Alerta de perigo")]
    public float warningDistance = 9f;

    [Header("Zona de perigo")]
    public Collider2D zonaPerigo;

    [Header("Ataque")]
    public float attackRange = 6f;
    public float attackCooldown = 2.5f;
    [Min(0f)]
    public float tempoPreparacaoAtaque = 0.5f;
    public float projectileSpeed = 6f;
    public int projectileDamage = 2;

    [Header("Feitico")]
    public GameObject projectilePrefab;
    public UnityEngine.Transform firePoint;

    [Header("Petrificacao")]
    public float duracaoPetrificacao = 2f;
    private bool petrificacaoAtivada;

    [Header("Animacoes DragonBones")]
    public UnityArmatureComponent armature;

    public string animacaoAndando = "andando";
    public string animacaoAtaque = "ataque";

    public float duracaoAnimacaoAtaque = 0.8f;

    private bool warningPlayed;
    private float nextAttackTime;

    private Coroutine rotinaAtaque;

    private void Start()
    {
        FindPlayer();

        if (projectilePrefab == null)
            Debug.LogError("Medusa: configure o Projectile Prefab!");

        if (zonaPerigo == null)
            Debug.LogError("Medusa: configure a zona de perigo da arena!");

        if (firePoint == null)
            Debug.LogWarning("Medusa: configure o FirePoint nos olhos!");

        if (armature == null)
            armature = GetComponentInChildren<UnityArmatureComponent>(true);

        if (armature == null)
            Debug.LogError("Medusa: UnityArmatureComponent nao encontrado!");
        else
            TocarAnimacaoAndando();
    }

    private void Update()
    {
        if (player == null)
        {
            FindPlayer();

            if (player == null)
                return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance <= warningDistance && !warningPlayed)
        {
            warningPlayed = true;

            if (AudioManager.Instance != null)
                AudioManager.Instance.TocarAvisoMedusa();
        }

        if (distance > warningDistance + 1f)
            warningPlayed = false;

        if (rotinaAtaque == null &&
            Time.time >= nextAttackTime &&
            PodeAtacarJogador(distance))
        {
            rotinaAtaque = StartCoroutine(ExecutarAtaque());
        }
    }

    private void FindPlayer()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
    }

    private bool PodeAtacarJogador(float distancia)
    {
        return distancia <= attackRange &&
            projectilePrefab != null &&
            zonaPerigo != null && zonaPerigo.isActiveAndEnabled &&
            player.TryGetComponent(out PlayerHealth vidaJogador) &&
            !vidaJogador.EstaMorrendo &&
            player.TryGetComponent(out Collider2D colisorJogador) &&
            colisorJogador.isActiveAndEnabled &&
            zonaPerigo.Distance(colisorJogador).isOverlapped;
    }

    // CHAMADA PELO EnemyHealth QUANDO A VIDA CHEGAR A 70%.
    public void AtivarPetrificacao()
    {
        if (petrificacaoAtivada)
            return;

        if (player == null)
            FindPlayer();

        if (player == null)
        {
            Debug.LogWarning("Medusa: jogador nao encontrado para petrificar.");
            return;
        }

        PlayerController controle =
            player.GetComponent<PlayerController>();

        if (controle == null)
            controle = player.GetComponentInParent<PlayerController>();

        if (controle == null)
        {
            Debug.LogError("Medusa: PlayerController nao encontrado no jogador!");
            return;
        }

        petrificacaoAtivada = true;

        controle.Petrificar(duracaoPetrificacao);

        Debug.Log("MEDUSA ATIVOU A PETRIFICACAO!");
    }

    private IEnumerator ExecutarAtaque()
    {
        nextAttackTime = Time.time + attackCooldown;
        Vector2 alvo = player.position;

        if (armature != null)
            armature.animation.Play(animacaoAtaque, 1);

        if (AudioManager.Instance != null)
            AudioManager.Instance.TocarAtaqueMedusa();

        yield return new WaitForSeconds(tempoPreparacaoAtaque);

        if (player != null &&
            PodeAtacarJogador(Vector2.Distance(transform.position, player.position)))
        {
            DispararFeitico(alvo);
        }

        float tempoRestanteAnimacao =
            duracaoAnimacaoAtaque - tempoPreparacaoAtaque;

        if (tempoRestanteAnimacao > 0f)
            yield return new WaitForSeconds(tempoRestanteAnimacao);

        TocarAnimacaoAndando();
        rotinaAtaque = null;
    }

    private void DispararFeitico(Vector2 alvo)
    {
        Vector3 spawnPosition = firePoint != null
            ? firePoint.position
            : transform.position;

        Vector2 direction =
            (alvo - (Vector2)spawnPosition).normalized;

        GameObject projectile = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity
        );

        MedusaProjectile projectileScript =
            projectile.GetComponent<MedusaProjectile>();

        if (projectileScript == null)
        {
            Debug.LogError("Prefab precisa ter MedusaProjectile!");
            Destroy(projectile);
            return;
        }

        projectileScript.Initialize(
            direction,
            projectileSpeed,
            projectileDamage,
            transform
        );

        Debug.Log("Medusa lancou um feitico pelos olhos!");
    }

    private void TocarAnimacaoAndando()
    {
        if (armature == null)
            return;

        armature.animation.Play(animacaoAndando, 0);
    }

    private void OnDisable()
    {
        if (rotinaAtaque == null)
            return;

        StopCoroutine(rotinaAtaque);
        rotinaAtaque = null;
    }
}
