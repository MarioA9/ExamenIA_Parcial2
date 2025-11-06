using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using TMPro;

public class BobSPA : MonoBehaviour
{
    private float health;
    public float maxHealth = 5;

    public Transform player;
    private PlayerMovement playerScript;

    private float distanceToPlayer;
    private bool lineOfSight = false;

    public Transform[] patrolPoints = new Transform[4];
    private int patrolIndex = 0;
    public float distanceCheck = 1;

    private NavMeshAgent agentSmith;

    public TextMeshProUGUI fleeText;
    public TextMeshProUGUI chaseText;

    public float viewDistance = 10f;
    public float viewAngle = 45f;

    public float shootRange = 7f;
    public float shootCooldown = 1.5f;
    private float shootTimer = 0f;

    // 🔫 Prefab de bala
    public GameObject bulletPrefab;
    public Transform firePoint;

    // ⚔️ Ataque final
    public float collisionAttackRange = 1.2f;

    private void Start()
    {
        health = maxHealth;
        gameObject.TryGetComponent(out agentSmith);

        if (player != null)
            playerScript = player.GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        // ⚠️ Si el jugador está muerto, ignorarlo completamente y patrullar
        if (playerScript == null || playerScript.playerHealth <= 0)
        {
            Patrol();
            return;
        }

        // Calcular distancia y visión
        distanceToPlayer = Vector3.Distance(transform.position, player.position);
        lineOfSight = PlayerInFOV();

        // Si el jugador tiene poca vida, Bob hace ataque final
        if (playerScript.playerHealth <= playerScript.lowHealthThreshold)
        {
            FinalAttack();
            return;
        }

        // Si Bob no ve al jugador → patrulla
        if (!lineOfSight)
        {
            Patrol();
            return;
        }

        // Si lo ve pero está lejos → acercarse
        if (distanceToPlayer > shootRange)
        {
            MoveTowardsPlayer();
        }
        else
        {
            // Si lo ve y está en rango → quedarse quieto y disparar
            agentSmith.SetDestination(transform.position);
            TryShoot();
        }
    }

    private bool PlayerInFOV()
    {
        Vector3 dirToPlayer = (player.position - transform.position).normalized;

        if (distanceToPlayer > viewDistance)
            return false;

        float angleToPlayer = Vector3.Angle(transform.forward, dirToPlayer);
        if (angleToPlayer > viewAngle / 2)
            return false;

        if (Physics.Raycast(transform.position, dirToPlayer, out RaycastHit hit, distanceToPlayer))
        {
            if (hit.collider.gameObject.TryGetComponent(out PlayerMovement _))
                return true;
        }
        return false;
    }

    private void Patrol()
    {
        if (patrolPoints.Length == 0) return;

        if (Vector3.Distance(patrolPoints[patrolIndex].position, transform.position) < distanceCheck)
        {
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
        }

        agentSmith.SetDestination(patrolPoints[patrolIndex].position);
    }

    private void MoveTowardsPlayer()
    {
        agentSmith.SetDestination(player.position);
    }

    private void TryShoot()
    {
        shootTimer -= Time.deltaTime;
        if (shootTimer <= 0f)
        {
            Shoot();
            shootTimer = shootCooldown;
        }
    }

    private void Shoot()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            // Rotar hacia el jugador antes de disparar
            Vector3 lookDir = (player.position - transform.position);
            lookDir.y = 0;
            if (lookDir != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(lookDir);

            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 dir = (player.position - firePoint.position).normalized;
                rb.linearVelocity = dir * 10f; // velocidad bala
            }
        }
    }

    private void FinalAttack()
    {
        agentSmith.SetDestination(player.position);
        if (distanceToPlayer <= collisionAttackRange)
        {
            playerScript.TakeDamage(5);
            Debug.Log("Bob hizo un ataque final al jugador");
        }
    }

    public void GetHit()
    {
        health -= 9;
        Debug.Log("Was hit! Only have " + health + " hp left.");
    }
}
