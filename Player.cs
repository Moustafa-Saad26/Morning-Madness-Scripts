using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class Player : MonoBehaviour
{
    
    public static Player Instance { get; private set; }
    
    private KitchenItemSO currentItemSO;
    private GameObject currentItemGO;
    
    private CharacterController characterController;
    private Animator animator;
    
    private float gravity = -15f;
    private Vector3 velocity;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 5f;
    
    private const string IS_MOVING_BOOL = "isMoving";
    private const string IS_PICKING = "isPicking";
    private const string IS_SEARCHING = "isSearching";
    private const string IS_COOKING = "isCooking";
    private const string IS_HOLDING = "isHolding";
   
    private float footstepTimer;
    private float footstepTimerMax = 0.3f;
    
    [SerializeField] private GameObject raycastOrigin;
    [SerializeField] private LayerMask interactableLayerMask;
    private KitchenFurniture currentSelected;

    [SerializeField] private GameObject holdPoint;
    
    

    private void Awake()
    {
        Instance = this;
        animator = GetComponent<Animator>();
        characterController = GetComponent<CharacterController>();
    }

    private void Start()
    {
        animator.SetBool(IS_MOVING_BOOL, false);
        GameInput.Instance.OnInteractPerformed += GameInput_OnInteractPerformed;
        GameInput.Instance.OnInteractAlternatePerformed += GameInput_OnInteractAlternatePerformed;
        currentItemSO = null;
        currentItemGO = null;
        
    }

    private void GameInput_OnInteractPerformed(object sender, EventArgs e)
    {
        if (currentSelected != null)
        {
            currentSelected.Interact(this);
            return;
        }

        if (GameManager.Instance.GetGameState() == GameManager.GameState.Waiting)
        {
            GameManager.Instance.SetGameState(GameManager.GameState.Playing);
            return;
        }
    }

    
    private void GameInput_OnInteractAlternatePerformed(object sender, EventArgs e)
    {
        if (currentSelected != null)
        {
            currentSelected.InteractAlt(this);
        }
    }

    private void Update()
    {
        CheckMovement();
        if (GameManager.Instance.GetGameState() == GameManager.GameState.Playing)
        {
            CheckInteraction();        
        }
        
    }

    

    private void CheckMovement()
    {
        Vector2 inputVector2D = GameInput.Instance.GetMovementVectorNormalized();
        Vector3 inputVector = new Vector3(inputVector2D.x, 0f, inputVector2D.y);
        Vector3 moveDistance = inputVector * (moveSpeed * Time.deltaTime);
        if (moveDistance != Vector3.zero) // if we are moving
        {
            // Move player in X-Z plane
            characterController.Move(moveDistance); 
            // Rotate player to face direction of movement
            transform.forward = Vector3.Slerp(transform.forward, inputVector, Time.deltaTime * rotationSpeed); 
            animator.SetBool(IS_MOVING_BOOL, true);
            
            // Play footstep sound
            footstepTimer -= Time.deltaTime;
            if (footstepTimer <= 0)
            {
                SoundManager.Instance.PlayFootsteps();
                footstepTimer = footstepTimerMax;
            }
            //
        }
        else // if we are not moving
        {
            // Play Idle Animation
            animator.SetBool(IS_MOVING_BOOL, false);
        }
        
        // Apply gravity to avoid floating
        if (characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = -5f; // keep grounded
        }

        velocity.y += gravity * Time.deltaTime;

        // Apply gravity
        characterController.Move(velocity * Time.deltaTime);

    }
    
    private void CheckInteraction()
    {
        bool rayHit = Physics.Raycast(raycastOrigin.transform.position, transform.forward, out RaycastHit hit, 1f, interactableLayerMask);
        if (rayHit) // if raycast hits something
        {
            if (hit.collider.TryGetComponent(out KitchenFurniture kitchenFurniture)) // if we hit a cabinet
            {
                if (this.currentSelected == kitchenFurniture) // if we are already selecting this cabinet
                {
                    return;
                }

                if (kitchenFurniture != this.currentSelected) // if we are not selecting this cabinet
                {
                    this.currentSelected?.DeSelect();
                    this.currentSelected = kitchenFurniture;
                    this.currentSelected.Select();
                }
            }
            else // if we hit something else other than a cabinet
            {
                this.currentSelected?.DeSelect();
                this.currentSelected = null;
            }
        }
        else // if raycast doesn't hit anything'
        {
            this.currentSelected?.DeSelect();
            this.currentSelected = null;
        }
    }

    public void PlaySearchingAnimation()
    {
        animator.SetBool(IS_SEARCHING, true);
    }

    public void StopSearchingAnimation()
    {
        animator.SetBool(IS_SEARCHING, false);
    }
    
    public void PlayPickingAnimation()
    {
        animator.SetTrigger(IS_PICKING);
    }
    
    public void PlayCookingAnimation()
    {
        animator.SetBool(IS_COOKING, true);
    }

    public void StopCookingAnimation()
    {
        animator.SetBool(IS_COOKING, false);
    }

    public void PlayHoldingAnimation()
    {
        animator.SetBool(IS_HOLDING, true);
    }
    
    public void StopHoldingAnimation()
    {
        animator.SetBool(IS_HOLDING, false);
    }

    public Transform GetPlayerHoldPoint()
    {
        return holdPoint.transform;
    }

    public void SetCurrentItem(KitchenItemSO itemSO, GameObject itemGO)
    {
        currentItemSO = itemSO;
        currentItemGO = itemGO;

        if (currentItemGO == null) return;
        currentItemGO.transform.SetParent(GetPlayerHoldPoint());
        currentItemGO.transform.localPosition = Vector3.zero;
        currentItemGO.transform.localRotation = Quaternion.identity;
    }
    
    public KitchenItemSO GetCurrentItemSO()
    {
        return currentItemSO;
    }
    
    public GameObject GetCurrentItemGO()
    {
        return currentItemGO;
    }

    public void ClearCurrentItem()
    {
        currentItemSO = null;
        currentItemGO = null;
    }

    public bool IsHoldingItem()
    {
        return currentItemSO != null;
    }
    
    
    
}
