using UnityEngine;
using System;
using SOs;
using Unity.Cinemachine;

public class Stove : PlaceholderFurniture
{
    
    public static Stove Instance { get; private set; }
    
    [SerializeField] private KitchenItemSO potSO_Ref;
    [SerializeField] private KitchenItemSO panSO_Ref;
    [SerializeField] private KitchenItemSO eggSO_Ref;
    [SerializeField] private KitchenItemSO cookedEggCompleteSO_Ref;
    [SerializeField] private KitchenItemSO boiledEggOneCompleteSO_Ref;
    [SerializeField] private KitchenItemSO boiledEggTwoCompleteSO_Ref;
    [SerializeField] private GameObject arrowIcon;

    [SerializeField] private ErrorUI errorUI;
    [SerializeField] private ProgressBarUI progressBarUI;

    [SerializeField] private GameObject helpUI;
    [SerializeField] private GameObject cookingUI;
    
    [SerializeField] private ParticleSystem fireParticles;
    private AudioSource audioSource;

    private float fryingTimer;
    private float fryingTimerMax = 10f;
    
    private State state;
    public enum State 
    {
        Empty,
        HasContainer,
        Working,
        Finished
    }

    private new void Awake()
    {
        base.Awake();
        Instance = this;
    }
   
    private void Start()
    {
        arrowIcon.SetActive(false);
        state = State.Empty;
        helpUI.SetActive(false);
        cookingUI.SetActive(false);
        audioSource = GetComponent<AudioSource>();
        fireParticles.Stop();
    }

    private void Update()
    {
        if (state == State.Working)
        {
            fryingTimer += Time.deltaTime;
            progressBarUI.Show();
            progressBarUI.SetProgress(fryingTimer / fryingTimerMax);
            if (fryingTimer >= fryingTimerMax)
            {
                fryingTimer = 0f;
                fireParticles.Stop();
                progressBarUI.Hide();
                state = State.Finished;
                if (currentItemGO.TryGetComponent(out Pan pan))
                {
                    Destroy(currentItemGO);
                    ClearCurrentItem();
                    StartCoroutine(Wait(0.1f));
                    GameObject spawnedCookedEggComplete = Instantiate(cookedEggCompleteSO_Ref.GetVisualPrefab(), topPoint.transform.position, Quaternion.identity);
                    SetCurrentItem(cookedEggCompleteSO_Ref, spawnedCookedEggComplete);
                }
                else if (currentItemGO.TryGetComponent(out Pot pot))
                {
                    if (pot.GetEggsCount() == 1)
                    {
                        Destroy(currentItemGO);
                        ClearCurrentItem();
                        StartCoroutine(Wait(0.1f));
                        GameObject spawnedBoiledEggOneComplete = Instantiate(boiledEggOneCompleteSO_Ref.GetVisualPrefab(), topPoint.transform.position, Quaternion.identity);
                        SetCurrentItem(boiledEggOneCompleteSO_Ref, spawnedBoiledEggOneComplete);
                    }
                    else if (pot.GetEggsCount() == 2)
                    {
                        Destroy(currentItemGO);
                        ClearCurrentItem();
                        StartCoroutine(Wait(0.1f));
                        GameObject spawnedBoiledEggTwoComplete = Instantiate(boiledEggTwoCompleteSO_Ref.GetVisualPrefab(), topPoint.transform.position, Quaternion.identity);
                        SetCurrentItem(boiledEggTwoCompleteSO_Ref, spawnedBoiledEggTwoComplete);
                    }
                }
                // FRIED or BOILED EGG
            }
        }

        if (state == State.Finished)
        {
            TurnOff();
        }
    }

    public override void Interact(Player player)
    {
        if (state == State.Empty) // stove is off - has no pan or pot
        {
            if (player.GetCurrentItemSO() == panSO_Ref || player.GetCurrentItemSO() == potSO_Ref)
            { 
                arrowIcon.SetActive(false);
                player.PlayPickingAnimation();
                SoundManager.Instance.PlayPickedUpSound(transform.position);
                SetCurrentItem(player.GetCurrentItemSO(), player.GetCurrentItemGO());
                StartCoroutine(Wait(0.1f));
                player.ClearCurrentItem();
                state = State.HasContainer;

            }
            else
            {
                SoundManager.Instance.PlayErrorSound(transform.position);
            }
        }

        else if (state == State.HasContainer) // has Empty Pot or Pan
        {
            if (!player.IsHoldingItem() && currentItemSO != null)
            {
                // we give the Pan or Pot to the player
                player.PlayPickingAnimation();
                SoundManager.Instance.PlayPickedUpSound(transform.position);

                player.SetCurrentItem(currentItemSO, currentItemGO);
                StartCoroutine(Wait(0.1f));
                ClearCurrentItem();
                state = State.Empty;
            }
            else if (player.GetCurrentItemSO() == eggSO_Ref) // Check if the player has egg, we put it inside the Pan or Pot
            {
                if (currentItemGO.TryGetComponent(out Pan pan))
                {
                    if (pan.IsFull())
                    {
                        SoundManager.Instance.PlayErrorSound(transform.position);
                        return;
                    }
                    SoundManager.Instance.PlayPickedUpSound(transform.position);
                    player.PlayPickingAnimation();
                    arrowIcon.SetActive(false);
                    pan.SetCurrentItem(player.GetCurrentItemSO(), player.GetCurrentItemGO());
                    StartCoroutine(Wait(0.1f));
                    player.ClearCurrentItem();
                }
                else if (currentItemGO.TryGetComponent(out Pot pot))
                {
                    if (pot.IsFull())
                    {
                        SoundManager.Instance.PlayErrorSound(transform.position);
                        return;
                    }
                    SoundManager.Instance.PlayPickedUpSound(transform.position);
                    player.PlayPickingAnimation();
                    arrowIcon.SetActive(false);
                    pot.SetCurrentItem(player.GetCurrentItemSO(), player.GetCurrentItemGO());
                    StartCoroutine(Wait(0.1f));
                    player.ClearCurrentItem();
                }
            }
            else
            {
                SoundManager.Instance.PlayErrorSound(transform.position);
            }
        }
        
        else if (state == State.Working)
        {
            SoundManager.Instance.PlayErrorSound(transform.position);
        }
        
        else if (state == State.Finished)
        {
            if (player.IsHoldingItem())
            {
                SoundManager.Instance.PlayErrorSound(transform.position);
            }
            else
            {
                player.PlayPickingAnimation();
                SoundManager.Instance.PlayPickedUpSound(transform.position);
                player.SetCurrentItem(currentItemSO, currentItemGO);
                StartCoroutine(Wait(0.1f));
                ClearCurrentItem();
                state = State.Empty;
            }
        }
    }

    
    
    public override void InteractAlt(Player player)
    { // R is pressed
        if (state == State.Empty)
        {
            errorUI.ShowError();
        }
        else if (state == State.HasContainer)
        {
            // Stove has a Pan or Pot
            // need to check if Pan or Pot are empty or not, if empty we prompt that there is no reason to turn Stove, if not we turn it on 
            if(currentItemGO.TryGetComponent(out Pan pan))
            {
                if (pan.IsFull())
                {
                    // Turn on Stove
                    TurnOn();
                }
                else
                {
                    SoundManager.Instance.PlayErrorSound(transform.position);
                }
            }
            else if (currentItemGO.TryGetComponent(out Pot pot))
            {
               
                if (pot.IsFull() || pot.HasEggs())
                {
                    TurnOn();
                }
                else
                {
                    SoundManager.Instance.PlayErrorSound(transform.position);
                }
            }
            else // Container is empty, need to prompt that there is no reason to turn Stove
            {
                errorUI.ShowError();
                SoundManager.Instance.PlayErrorSound(transform.position);
            }
        } 
        else if (state == State.Working)
        {
            SoundManager.Instance.PlayErrorSound(transform.position);
        }
        else if (state == State.Finished)
        {
            SoundManager.Instance.PlayErrorSound(transform.position);
        }
    }

    private void TurnOn()
    {
        helpUI.SetActive(false);
        cookingUI.SetActive(true);
        SoundManager.Instance.PlayFryingSound(this.audioSource, transform.position);
        fireParticles.Play();
        state = State.Working;
    }
    
    private void TurnOff()
    {
        SoundManager.Instance.StopFryingSound(this.audioSource);
        fireParticles.Stop();
    }
    
    public override void Select()
    {
        base.Select();
        if (state == State.Working)
        {
            cookingUI.SetActive(true);
        }
        else
        {
            helpUI.SetActive(true);   
        }
        
    }

    public override void DeSelect()
    {
        base.DeSelect();
        helpUI.SetActive(false);
        cookingUI.SetActive(false);
    }

    public void ShowIcon()
    {
        arrowIcon.SetActive(true);
    }

    public State GetState()
    {
        return state;
    }

    public bool isContainerEmpty()
    {
        if (currentItemSO == null) return false;
        if (currentItemSO == panSO_Ref)
        {
            Pan pan = currentItemGO.GetComponent<Pan>();
            if(pan.IsFull()) return false;
            if(!pan.IsFull()) return true;
        }
        
        if(currentItemSO == potSO_Ref)
        {
            Pot pot = currentItemGO.GetComponent<Pot>();
            if(pot.IsFull()) return false;
            if(!pot.IsFull()) return true;
        }
        
        return false;
    }
   
}
