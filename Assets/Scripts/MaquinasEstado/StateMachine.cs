using UnityEngine;

public class StateMachine : MonoBehaviour
{
    public State initialState;
    public State currentState;

    [Header("Referencia global del Blackboard (opcional)")]
    public BlackboardManager blackboardManager;

    [HideInInspector] public Blackboard blackboard;
    [HideInInspector] public string lastCollisionTag;

    [Header("Configuración de movimiento libre")]
    [Tooltip("Velocidad general de movimiento (usada por los estados)")]
    public float moveSpeed = 3f;

    [Tooltip("Si tiene Rigidbody, se usará para mover con física")]
    public Rigidbody rb;

    [Tooltip("Usar movimiento físico (Rigidbody.MovePosition) o directo (Transform.Translate)")]
    public bool usePhysicsMovement = false;

    [Header("Control de transiciones (anti-loop)")]
    [Tooltip("Tiempo mínimo entre cambios de estado")]
    public float transitionCooldown = 1f;
    private bool transitionLocked = false;
    private float transitionTimer;

    private void Start()
    {
        // 🔍 Asignar Rigidbody si existe
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        // 🧠 Configurar Blackboard
        if (blackboardManager != null)
        {
            blackboard = blackboardManager.blackboard;
            Debug.Log($"{name} usando Blackboard global {blackboardManager.name}");
        }
        else
        {
            blackboard = new Blackboard();
            Debug.LogWarning($"{name} sin BlackboardManager, usando local");
        }

        // 📍 Guardar referencias útiles
        blackboard.Set("Player", GameObject.FindGameObjectWithTag("Player")?.transform);
        blackboard.Set("HomePosition", transform.position);

        // 🚀 Cambiar al estado inicial
        ChangeState(initialState);
    }

    private void Update()
    {
        if (transitionLocked)
        {
            transitionTimer -= Time.deltaTime;
            if (transitionTimer <= 0)
                transitionLocked = false;
        }

        if (currentState != null)
        {
            currentState.UpdateState(this);

            if (!transitionLocked)
                currentState.CheckTransitions(this);
        }
    }

    public void ChangeState(State state)
    {
        if (currentState == state || state == null) return;
        if (transitionLocked) return;

        if (currentState != null)
            currentState.ExitState(this);

        currentState = state;
        Debug.Log($"{name} cambiando a estado: {state?.name}");
        currentState.EnterState(this);

        transitionLocked = true;
        transitionTimer = transitionCooldown;
    }

    private void OnCollisionEnter(Collision collision)
    {
        lastCollisionTag = collision.gameObject.tag;
    }

    private void OnTriggerEnter(Collider other)
    {
        lastCollisionTag = other.gameObject.tag;
    }

    // 🧭 Función genérica para moverse hacia un punto (usada por los States)
    public void MoveTowards(Vector3 target)
    {
        Vector3 direction = (target - transform.position).normalized;
        Vector3 nextPos = transform.position + direction * moveSpeed * Time.deltaTime;

        if (usePhysicsMovement && rb != null)
        {
            rb.MovePosition(nextPos);
        }
        else
        {
            transform.position = nextPos;
        }
    }

    // 🧭 Función para rotar suavemente hacia un objetivo
    public void LookAtSmooth(Vector3 target, float rotationSpeed = 5f)
    {
        Vector3 direction = (target - transform.position);
        direction.y = 0;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion lookRot = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, rotationSpeed * Time.deltaTime);
        }
    }

    // 🔧 Utilidad: comprobar distancia con cualquier objeto
    public bool IsNear(Vector3 position, float distance)
    {
        return Vector3.Distance(transform.position, position) <= distance;
    }

    // 🔧 Devuelve posición aleatoria cercana (sin NavMesh)
    public Vector3 GetRandomNearbyPoint(float radius)
    {
        Vector3 randomDir = Random.insideUnitSphere * radius;
        randomDir.y = 0;
        return transform.position + randomDir;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 20f);
    }
}
