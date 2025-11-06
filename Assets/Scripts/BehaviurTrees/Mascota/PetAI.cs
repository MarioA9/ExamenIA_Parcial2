using System.Collections;
using UnityEngine;
using BehaviourTrees;

[RequireComponent(typeof(Rigidbody))]
public class MascotaBehaviour : MonoBehaviour
{
    [Header("Referencias")]
    public Transform jugador;
    public Transform hogar;

    [Header("Distancias")]
    public float rangoSeguimiento = 10f;  // sigue al jugador dentro de este rango
    public float rangoMaximo = 20f;       // si lo supera, regresa a casa

    [Header("Movimiento")]
    public float velocidadSeguimiento = 3f;
    public float velocidadRegreso = 4f;

    [Header("Espera antes de volver")]
    public float tiempoEspera = 2f;

    private BehaviourTree tree;
    private Rigidbody rb;

    // Variables internas
    private Vector3? destino = null;
    private float velocidadActual = 0f;
    private bool siguiendoJugador = false;
    private bool regresando = false;
    private bool idleActivo = false;
    private bool esperando = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        // --- CONDICIONES ---
        var jugadorCerca = new Leaf("JugadorCerca", new BehaviourTrees.Condition(() =>
        {
            float dist = Vector3.Distance(transform.position, jugador.position);
            return dist <= rangoSeguimiento;
        }));

        var jugadorMedio = new Leaf("JugadorMedio", new BehaviourTrees.Condition(() =>
        {
            float dist = Vector3.Distance(transform.position, jugador.position);
            return dist > rangoSeguimiento && dist <= rangoMaximo;
        }));

        var jugadorLejos = new Leaf("JugadorLejos", new BehaviourTrees.Condition(() =>
        {
            float dist = Vector3.Distance(transform.position, jugador.position);
            return dist > rangoMaximo;
        }));

        // --- ACCIONES ---
        var seguirJugador = new Leaf("SeguirJugador", new BehaviourTrees.ActionStrategy(() =>
        {
            siguiendoJugador = true;
            regresando = false;
            idleActivo = false;
        }));

        var irHogar = new Leaf("IrHogar", new BehaviourTrees.ActionStrategy(() =>
        {
            regresando = true;
            siguiendoJugador = false;
            idleActivo = false;
        }));

        var idle = new Leaf("Idle", new BehaviourTrees.ActionStrategy(() =>
        {
            siguiendoJugador = false;
            regresando = false;
            idleActivo = true;
        }));

        // --- SECUENCIAS ---
        var seguirSecuencia = new Sequence("SeguirJugadorSecuencia");
        seguirSecuencia.AddChildren(jugadorCerca);
        seguirSecuencia.AddChildren(seguirJugador);

        var volverSecuencia = new Sequence("VolverHogarSecuencia");
        volverSecuencia.AddChildren(jugadorLejos);
        volverSecuencia.AddChildren(irHogar);

        var idleSecuencia = new Sequence("IdleSecuencia");
        idleSecuencia.AddChildren(jugadorMedio);
        idleSecuencia.AddChildren(idle);

        // --- SELECTOR PRINCIPAL ---
        var rootSelector = new Selector("ComportamientoMascota");
        rootSelector.AddChildren(volverSecuencia);   // prioridad 1 → regresar a casa
        rootSelector.AddChildren(idleSecuencia);     // prioridad 2 → estar en espera
        rootSelector.AddChildren(seguirSecuencia);   // prioridad 3 → seguir al jugador
        rootSelector.AddChildren(idle);              // fallback

        tree = new BehaviourTree("MascotaTree");
        tree.AddChildren(rootSelector);
    }

    private void Update()
    {
        float distancia = Vector3.Distance(transform.position, jugador.position);

        // --- Interrupción: si el jugador vuelve a entrar en rango, cancelar regreso ---
        if (regresando && distancia <= rangoSeguimiento)
        {
            StopAllCoroutines();
            esperando = false;
            regresando = false;
            siguiendoJugador = true;
            idleActivo = false;
        }

        // --- Esperar antes de volver a casa ---
        if (distancia > rangoMaximo && !esperando && !regresando)
        {
            StartCoroutine(EsperarAntesDeVolver());
        }

        // Procesar árbol principal
        tree.Process();

        // --- Actualización dinámica del destino ---
        if (siguiendoJugador && distancia <= rangoMaximo)
        {
            destino = jugador.position;
            velocidadActual = velocidadSeguimiento;
        }
        else if (regresando)
        {
            destino = hogar.position;
            velocidadActual = velocidadRegreso;

            // Si ya llegó al hogar
            if (Vector3.Distance(transform.position, hogar.position) < 0.5f)
            {
                regresando = false;
                idleActivo = true;
                destino = null;
            }
        }
        else if (idleActivo)
        {
            destino = null;
        }
    }

    private void FixedUpdate()
    {
        if (destino.HasValue)
        {
            Vector3 direccion = destino.Value - rb.position;
            direccion.y = 0f;

            if (direccion.magnitude > 0.1f)
            {
                rb.MoveRotation(Quaternion.Lerp(
                    rb.rotation,
                    Quaternion.LookRotation(direccion),
                    Time.fixedDeltaTime * 5f
                ));

                rb.MovePosition(rb.position + direccion.normalized * velocidadActual * Time.fixedDeltaTime);
            }
        }
    }

    private IEnumerator EsperarAntesDeVolver()
    {
        esperando = true;
        destino = null;
        siguiendoJugador = false;
        idleActivo = true;

        yield return new WaitForSeconds(tiempoEspera);

        esperando = false;
        idleActivo = false;
        regresando = true;
    }
}
