using System.Collections;
using TMPro.Examples;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    public float moveSpeed = 2.5f;
    public float rotationSpeed = 10f;

    [Header("Referências Internas")]
    public Animator animator;
    public Transform model; // objeto visual que contém o Animator

    [Header("Referências Externas")]
    public CameraController cameraController;

    private Rigidbody rb;
    private Vector3 inputDirection;
    private bool isAttacking = false;
    private bool isDefending = false;
    private bool flipped = false; // controla o "lado" do personagem

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        HandleInput();
        HandleRotation();
        UpdateAnimator();
    }

    void FixedUpdate()
    {
        Move();
        Vector3 pos = transform.position;
        pos.y = 0f;
        transform.position = pos;
    }

    // -----------------------------------------------
    void HandleInput()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        inputDirection = new Vector3(horizontal, 0f, vertical);

        // Flip manual (troca de lado/lado dominante)
        if (Input.GetKeyDown(KeyCode.C))
        {
            flipped = !flipped;
            Vector3 scale = model.localScale;
            scale.x = flipped ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x);
            model.localScale = scale;
        }

        // Ataque (botão esquerdo do mouse)
        if (Input.GetMouseButtonDown(0) && !isAttacking)
        {
            StartCoroutine(Attack());
        }

        // Defesa (botão direito do mouse)
        if (Input.GetMouseButton(1))
        {
            isDefending = true;
            animator.SetBool("IsDefending", true);
        }
        else
        {
            isDefending = false;
            animator.SetBool("IsDefending", false);
        }
    }

    void HandleRotation()
    {
        // A rotação do player segue sempre o ângulo Y da câmera (apenas no modo 3ª pessoa)
        if (cameraController.GetActiveCameraMode() == 3)
        {
            Transform cam = cameraController.GetActiveCameraTransform();
            Vector3 camForward = cam.forward;
            camForward.y = 0f; // mantém o nível do chão

            if (camForward.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(camForward);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            }
        }
    }

    void Move()
    {
        // Se estiver atacando, não mover
        if (isAttacking)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        // Se estiver defendendo, apenas ficar parado (sem deslizar)
        if (isDefending)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        // Movimento normal
        Transform cam = cameraController.GetActiveCameraTransform();
        int camMode = cameraController.GetActiveCameraMode();

        // direção da câmera (apenas eixo horizontal)
        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        // calcula direção final do movimento
        Vector3 moveDir = camForward * inputDirection.z + camRight * inputDirection.x;
        moveDir.y = 0f;

        Vector3 velocity = moveDir.normalized * moveSpeed;
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);

        // Calcula o movimento "frontal" para a animação (andar pra frente ou pra trás)
        float forwardAmount = Vector3.Dot(transform.forward, moveDir.normalized);
        animator.SetFloat("Speed", forwardAmount);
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
        yield return new WaitForSeconds(0.8f);
        animator.SetBool("IsAttacking", false);
        isAttacking = false;
    }

    public void TakeHit(bool defending)
    {
        if (defending)
            animator.Play("apanhou defendendo");
        else
            animator.Play("apanhou");
    }
}
