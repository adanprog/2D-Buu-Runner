using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Controla el movimiento del jugador: saltos y agacharse.</summary>
public class PlayerMovement : MonoBehaviour {

    /// <summary>Componente Rigidbody2D del jugador</summary>
    [SerializeField] private Rigidbody2D rb;
    /// <summary>Transform del sprite/modelo visual del jugador</summary>
    [SerializeField] private Transform Buu;
    /// <summary>Fuerza aplicada al saltar</summary>
    [SerializeField] private float jumpForce = 10f;
    /// <summary>Layer de detección del suelo</summary>
    [SerializeField] private LayerMask groundLayer;
    /// <summary>Posición de referencia de los pies para detección del suelo</summary>
    [SerializeField] private Transform feetPos;
    /// <summary>Distancia de detección para el suelo</summary>
    [SerializeField] private float groundDistance = 0.25f;
    /// <summary>Duración máxima del salto mientras se mantiene presionado</summary>
    [SerializeField] private float jumpTime = 0.3f;
    /// <summary>Altura de escala al agacharse</summary>
    [SerializeField] private float crouchHeight = 0.5f;
    /// <summary>Altura de escala normal</summary>
    [SerializeField] private float normalHeight = 1f;

    /// <summary>Indica si el jugador está en el suelo</summary>
    private bool isGrounded = false;
    /// <summary>Indica si el jugador está saltando</summary>
    private bool isJumping = false;
    /// <summary>Indica si el jugador está agachado</summary>
    private bool isCrouching = false;
    /// <summary>Temporizador para el salto prolongado</summary>
    private float jumpTimer;
    /// <summary>Asset de acciones de entrada</summary>
    [SerializeField] private InputActionAsset inputActions;
    
    /// <summary>Acción de entrada para saltar</summary>
    private InputAction jumpAction;
    /// <summary>Acción de entrada para agacharse</summary>
    private InputAction crouchAction;

    /// <summary>Inicializa referencias y acciones de entrada</summary>
    private void Start() {
        if (inputActions == null) {
            Debug.LogError("Input Actions asset not assigned!");
            return;
        }
        
        // Si Buu no está asignado, busca un child llamado "Buu"
        if (Buu == null) {
            Buu = transform.Find("Buu");
            if (Buu == null) {
                Debug.LogError("Buu transform not found! Assign it in the inspector or create a child GameObject named 'Buu'");
                return;
            }
        }
        
        jumpAction = inputActions.FindAction("Jump");
        crouchAction = inputActions.FindAction("Crouch");
        
        if (jumpAction == null) {
            Debug.LogError("Jump action not found in Input Actions!");
        }
        if (crouchAction == null) {
            Debug.LogError("Crouch action not found in Input Actions!");
        }
    }

    /// <summary>Habilita las acciones de entrada cuando el script se activa</summary>
    private void OnEnable() {
        if (jumpAction != null) {
            jumpAction.Enable();
        }
        if (crouchAction != null) {
            crouchAction.Enable();
        }
    }

    /// <summary>Deshabilita las acciones de entrada cuando el script se desactiva</summary>
    private void OnDisable() {
        if (jumpAction != null) {
            jumpAction.Disable();
        }
        if (crouchAction != null) {
            crouchAction.Disable();
        }
    }

    /// <summary>Actualiza el estado del jugador (salto, agacharse, detección de suelo)</summary>
    private void Update() {
        if (jumpAction == null || crouchAction == null) return;
        
        isGrounded = Physics2D.OverlapCircle(feetPos.position, groundDistance, groundLayer);

        // JUMP
        if (isGrounded && jumpAction.WasPressedThisFrame()) {
            isJumping = true;
            rb.linearVelocity = Vector2.up * jumpForce;
            // Reproducir sonido de salto
            if (AudioManager.Instance != null) {
                AudioManager.Instance.PlayJumpSFX();
            }
        }

        if (isJumping && jumpAction.IsPressed()) {
            if(jumpTimer < jumpTime) {
                rb.linearVelocity = Vector2.up * jumpForce;
                jumpTimer += Time.deltaTime;
            } else {
                isJumping = false;
            }
        }

        if (jumpAction.WasReleasedThisFrame()) {
            isJumping = false;
            jumpTimer = 0;
        }

        // CROUCH
        if (isGrounded && crouchAction.IsPressed()) {
            isCrouching = true;
            Buu.localScale = new Vector3(Buu.localScale.x, crouchHeight, Buu.localScale.z);
        } else if (!crouchAction.IsPressed() && isCrouching) {
            isCrouching = false;
            Buu.localScale = new Vector3(Buu.localScale.x, normalHeight, Buu.localScale.z);
        }
    }
}
