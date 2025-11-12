using UnityEngine;
using System.Collections;

public class AutonomousController : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    public float moveSpeed = 2.5f;
    public float rotationSpeed = 10f;
    public float attackRange = 2.2f;
    public float defenseChance = 0.2f; // 20% de chance de defender
    public float idleDelay = 1.5f; // tempo parado antes de agir de novo

    [Header("Referências")]
    public Animator animator;
    public Transform model;   // mesmo conceito do Player
    public Transform target;  // referência ao Player

    private Rigidbody rb;
    private bool isAttacking = false;
    private bool isDefending = false;
    private bool flipped = false;
    private bool isIdle = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        if (target == null)
            Debug.LogWarning("O Bot precisa de uma referência para o Player em 'target'.");
    }

    void Update()
    {
        if (isIdle || isAttacking) return;

        Think();       // decide o que fazer
        HandleRotation();
        UpdateAnimator();
    }

    void FixedUpdate()
    {
        if (!isDefending && !isAttacking && !isIdle)
            Move();
        else
            rb.linearVelocity = Vector3.zero;
        
    }

    // -----------------------------------------------
    void Think()
    {
        if (target == null) return;

        Vector3 direction = (target.position - transform.position);
        direction.y = 0;
        float distance = direction.magnitude;

        // Decide ação com base na distância
        if (distance > attackRange)
        {
            // Aproxima do player
            inputDirection = direction.normalized;
        }
        else
        {
            // Dentro da distância de ataque → decide ação
            inputDirection = Vector3.zero;

            float random = Random.value;
            if (random < defenseChance)
            {
                StartCoroutine(Defend());
            }
            else
            {
                StartCoroutine(Attack());
            }
        }
    }

    void HandleRotation()
    {
        if (target == null) return;

        Vector3 lookDir = (target.position - transform.position);
        lookDir.y = 0;

        if (lookDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotationSpeed);
        }
    }

    Vector3 inputDirection = Vector3.zero;

    void Move()
    {
        Vector3 velocity = inputDirection.normalized * moveSpeed;
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);
    }

    void UpdateAnimator()
    {
        float forwardAmount = Vector3.Dot(transform.forward, inputDirection.normalized);
        animator.SetFloat("Speed", forwardAmount);
    }

    IEnumerator Attack()
    {
        isAttacking = true;
        animator.SetBool("IsAttacking", true);
        animator.Play("ataque 1");
        yield return new WaitForSeconds(1f);
        animator.SetBool("IsAttacking", false);
        isAttacking = false;

        StartCoroutine(IdlePause());
    }

    IEnumerator Defend()
    {
        isDefending = true;
        animator.SetBool("IsDefending", true);
        yield return new WaitForSeconds(Random.Range(1f, 2f));
        animator.SetBool("IsDefending", false);
        isDefending = false;

        StartCoroutine(IdlePause());
    }

    IEnumerator IdlePause()
    {
        isIdle = true;
        yield return new WaitForSeconds(idleDelay);
        isIdle = false;
    }

    public void TakeHit(bool defending)
    {
        if (defending)
            animator.Play("apanhou defendendo");
        else
            animator.Play("apanhou");
    }
}
