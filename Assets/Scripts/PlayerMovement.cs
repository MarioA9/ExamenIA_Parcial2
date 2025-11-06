using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;
    private MaiActions actions;
    public float speed = 2;

    // ❤️ Vida
    public int playerHealth = 20;
    public int lowHealthThreshold = 5;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        actions = new MaiActions();
        actions.Gameplay.Enable();
    }

    private void Update()
    {
        if (playerHealth <= 0)
        {
            Debug.Log("Jugador derrotado!");
            return; // No permitir movimiento si está muerto
        }

        Vector2 input = actions.Gameplay.Move.ReadValue<Vector2>();
        controller.Move(new Vector3(input.x, 0, input.y) * Time.deltaTime * speed);
    }

    public void TakeDamage(int damage)
    {
        if (playerHealth <= 0) return;
        playerHealth -= damage;
        Debug.Log("Jugador recibió daño. Vida restante: " + playerHealth);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            TakeDamage(3);
            Destroy(other.gameObject);
        }
    }
}

