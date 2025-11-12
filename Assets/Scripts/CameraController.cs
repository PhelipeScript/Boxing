using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Referências")]
    public Transform player;
    public Transform playerModel;
    public Transform firstPersonCamera;
    public Transform thirdPersonCamera;
    public Transform panoramicCamera;
    public Transform cameraTarget; // 👈 novo alvo fixo para LookAt
    public float mouseSensitivity = 100f;
    public float distanceFromPlayer = 3f;

    private int activeCamera = 3;
    private float rotationY;
    private float rotationX;

    // --- Controle do flip suave ---
    private float flipProgress = 0f; // de 0 (ombro direito) a 1 (ombro esquerdo)
    private float targetFlip = 0f;   // alvo da interpolação

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        SwitchCamera(3);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchCamera(1);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchCamera(2);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SwitchCamera(3);

        if (Input.GetKeyDown(KeyCode.C))
        {
            // alterna o lado
            targetFlip = (targetFlip == 1f) ? 1f : 0f;
        }

        HandleCameraRotation();
    }

    void HandleCameraRotation()
    {
        if (activeCamera == 2) return; // panorâmica é fixa

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        rotationY += mouseX;
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -60f, 60f);

        // Interpola o flip suavemente (suavização de troca de ombro)
        flipProgress = Mathf.Lerp(flipProgress, targetFlip, Time.deltaTime * 5f);

        if (activeCamera == 1)
        {
            // --- Primeira pessoa ---
            Quaternion targetPlayerRot = Quaternion.Euler(0, rotationY, 0);
            player.rotation = Quaternion.Slerp(player.rotation, targetPlayerRot, Time.deltaTime * 10f);

            Quaternion camRotation = Quaternion.Euler(rotationX, rotationY, 0);
            firstPersonCamera.rotation = Quaternion.Slerp(firstPersonCamera.rotation, camRotation, Time.deltaTime * 10f);

            Vector3 targetPos = player.position + new Vector3(0, 1.7f, 0);
            firstPersonCamera.position = Vector3.Lerp(firstPersonCamera.position, targetPos, -0.2f);
        }
        else if (activeCamera == 3)
        {
            // --- Terceira pessoa ---
            Quaternion camRotation = Quaternion.Euler(rotationX, rotationY, 0);

            // calcula o offset lateral (transição suave entre ombros)
            float shoulderOffsetX = Mathf.Lerp(1.2f, -1.2f, flipProgress);
            Vector3 offset = new Vector3(shoulderOffsetX, 1.5f, -distanceFromPlayer);

            // posição desejada
            Vector3 desiredPosition = player.position + camRotation * offset;
            thirdPersonCamera.position = Vector3.Lerp(thirdPersonCamera.position, desiredPosition, Time.deltaTime * 10f);

            // sempre olha para o alvo fixo (não o centro do player)
            if (cameraTarget != null)
            {
                thirdPersonCamera.LookAt(cameraTarget.position);
            }
        }
    }

    void SwitchCamera(int mode)
    {
        activeCamera = mode;
        firstPersonCamera.gameObject.SetActive(mode == 1);
        panoramicCamera.gameObject.SetActive(mode == 2);
        thirdPersonCamera.gameObject.SetActive(mode == 3);
    }

    public Transform GetActiveCameraTransform()
    {
        return activeCamera switch
        {
            1 => firstPersonCamera,
            3 => thirdPersonCamera,
            2 => panoramicCamera,
            _ => thirdPersonCamera
        };
    }

    public int GetActiveCameraMode() => activeCamera;
}
