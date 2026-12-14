
using System.Collections.Generic;
using UnityEngine;

public class ZonaPerigoCobra : MonoBehaviour
{
    private CobraMiniboss cobra;

    private HashSet<Collider2D> jogadoresDentro =
        new HashSet<Collider2D>();

    private Transform jogadorDetectado;

    private void Awake()
    {
        cobra = GetComponentInParent<CobraMiniboss>();

        Collider2D colisor = GetComponent<Collider2D>();

        if (colisor == null)
        {
            Debug.LogError(
                "Zona da cobra precisa de um Collider2D!"
            );
            return;
        }

        colisor.isTrigger = true;

        if (cobra == null)
        {
            Debug.LogError(
                "Zona da cobra não encontrou CobraMiniboss!"
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (cobra == null || cobra.EstaMorta())
            return;

        Transform raiz = collision.transform.root;

        if (!raiz.CompareTag("Player"))
            return;

        jogadoresDentro.Add(collision);
        jogadorDetectado = raiz;

        cobra.AtualizarZonaPerigo(
            true,
            jogadorDetectado
        );
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!jogadoresDentro.Contains(collision))
            return;

        jogadoresDentro.Remove(collision);

        if (jogadoresDentro.Count == 0)
        {
            jogadorDetectado = null;

            if (cobra != null)
            {
                cobra.AtualizarZonaPerigo(
                    false,
                    null
                );
            }
        }
    }
}
