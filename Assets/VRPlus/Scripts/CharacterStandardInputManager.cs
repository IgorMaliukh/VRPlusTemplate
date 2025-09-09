using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterManager))]
[RequireComponent(typeof(PlayerInput))]
public class CharacterStandardInputManager : MonoBehaviour
{
    public Camera headCamera;
    public Transform trackingContainer;
    
    [SerializeField] private float mouseSensitivity = 10;
    [SerializeField] private float speed = 5;
    
    private CharacterManager m_characterManager;

    private PlayerInput m_playerInput;
    private InputAction m_moveAction;
    private InputAction m_lookAction;
    
    private float m_xRotation;

    private void Start()
    {
        Cursor.visible = false;
        m_characterManager = GetComponent<CharacterManager>();
        m_playerInput = GetComponent<PlayerInput>();
        SetupInputActions();
    }
    
    private void SetupInputActions()
    {
        m_moveAction = m_playerInput.actions["Move"];
        m_lookAction = m_playerInput.actions["Look"];
    }

    private void FixedUpdate()
    {
        UpdateLookInput();
        UpdateMoveInput();
    }

    void UpdateLookInput()
    {
        Vector2 lookInput = m_lookAction.ReadValue<Vector2>();
        Vector2 mousePositionDelta = lookInput * (mouseSensitivity * Time.fixedDeltaTime);

        m_xRotation -= mousePositionDelta.y;
        m_xRotation = Mathf.Clamp(m_xRotation, -80f, 80f);
        headCamera.transform.localRotation = Quaternion.Euler(m_xRotation, 0f, 0f);

        trackingContainer.transform.Rotate(Vector3.up * mousePositionDelta.x);
    }

    void UpdateMoveInput()
    {
        Vector2 moveInput = m_moveAction.ReadValue<Vector2>();
        Vector3 move = trackingContainer.transform.rotation * new Vector3(moveInput.x, 0, moveInput.y);
        m_characterManager.controller.Move(move * (speed * Time.fixedDeltaTime));
    }
}