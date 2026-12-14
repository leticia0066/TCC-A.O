
using System.Collections.Generic;
using UnityEngine;

public class ZonaPerigoEsqueleto : MonoBehaviour
{
    private EsqueletoMiniboss esqueleto;

    private HashSet<Collider2D> jogadoresDentro =
        new HashSet<Collider2D>();

    private Transform jogadorDetectado;

    private void Awake()
    {
        esqueleto = GetComponentInParent<EsqueletoMiniboss>();

        Collider2D colisor = GetComponent<Collider2D>();

        if (colisor == null)
        {
            Debug.LogError(
                "Zona de perigo precisa de um Collider2D!"
            );
            return;
        }

        colisor.isTrigger = true;

        if (esqueleto == null)
        {
            Debug.LogError(
                "Zona de perigo nao encontrou o EsqueletoMiniboss!"
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (esqueleto == null || esqueleto.EstaMorto())
            return;

        Transform raiz = collision.transform.root;

        if (!raiz.CompareTag("Player"))
            return;

        jogadoresDentro.Add(collision);
        jogadorDetectado = raiz;

        esqueleto.AtualizarZonaPerigo(
            true,
            jogadorDetectado
        );
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (jogadoresDentro.Contains(collision))
        {
            jogadoresDentro.Remove(collision);
        }

        if (jogadoresDentro.Count == 0)
        {
            jogadorDetectado = null;

            if (esqueleto != null)
            {
                esqueleto.AtualizarZonaPerigo(
                    false,
                    null
                );
            }
        }
    }
}
