using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using TMPro;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [SerializeField] private List<KitchenItemSO> possibleOutputs;
    [SerializeField] private FinishCabinet[] finishCabinets; 
    
    private List<KitchenItemSO> generationList;
    private List <KitchenItemSO> generatedRecipes;
    private List<KitchenItemSO> playerMadeRecipes;
    private int breakfastRecipeCount = 4;
    
    public event EventHandler OnRecipesGenerated;
    
    [SerializeField] private KitchenItemSO boiledEggOneCompleteSO_Ref;
    [SerializeField] private KitchenItemSO boiledEggTwoCompleteSO_Ref;
    
    [SerializeField] private float gameTime = 60f;
    private float currentTime;
    [SerializeField] private float waitTime = 10f;

    [SerializeField] private GameWinLoseUI gameWinUI;
    [SerializeField] private GameWinLoseUI gameLoseUI;
    [SerializeField] private GameObject pauseUI;
    [SerializeField] private GameObject settingsUI;
    
    [SerializeField] private ProgressBarUI gameTimerUI;
    [SerializeField] private GameObject startingUI;
    [SerializeField] private TextMeshProUGUI startingTimerText;
    private const string POP = "pop";
    [SerializeField] private Animator popAnimator;
    private float popTimer = 1;
    
    
    private int previousCount;
    private bool playSoundOneTime = true;

    public enum GameState
    {
        Waiting,
        Playing,
        Finished
    }

    private bool isPaused = false;
    private bool isUnpausable = true;
    private GameState gameState;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        gameWinUI.gameObject.SetActive(false);
        gameLoseUI.gameObject.SetActive(false);
        startingUI.SetActive(true);
        pauseUI.SetActive(false);
        startingTimerText.text = Mathf.CeilToInt(waitTime).ToString();
        gameTimerUI.Hide();
        generationList = new List<KitchenItemSO>();
        generationList = possibleOutputs;
        generatedRecipes = new List<KitchenItemSO>();
        playerMadeRecipes = new List<KitchenItemSO>();
        gameState = GameState.Waiting;
        GameInput.Instance.OnPausePerformed += GameInput_OnPausePerformed;
        popAnimator.SetTrigger(POP);
        StartCoroutine(GenerateRecipesDelayed(0.1f));
        
        
    }
/*
 * private void GameInput_OnPausePerformed(object sender, EventArgs e)
    {
        if (!isPaused)
        {
            Time.timeScale = 0;
            pauseUI.SetActive(true);
            isPaused = true;
        }
        else if (isPaused)
        {
            if (!isUnpausable) return;
            Time.timeScale = 1;
            pauseUI.SetActive(false);
            isPaused = false;
        }
 * 
 */
    private void GameInput_OnPausePerformed(object sender, EventArgs e)
    {
        if (!isPaused)
        {
            Time.timeScale = 0;
            pauseUI.SetActive(true);
            isPaused = true;
        }
        else if (isPaused)
        {
            if (!isUnpausable) return;
            Time.timeScale = 1;
            pauseUI.SetActive(false);
            isPaused = false;
        }
    }


    private void Update()
    {
        if (gameState == GameState.Waiting)
        {
            waitTime -= Time.deltaTime;
            popTimer -= Time.deltaTime;
            if (popTimer <= 0)
            {
                popAnimator.SetTrigger(POP);
                popTimer = 1;
            }
            startingTimerText.text = Mathf.CeilToInt(waitTime).ToString();
            if (waitTime <= 0)
            {
                gameState = GameState.Playing;
            }
        }

        if (gameState == GameState.Playing)
        {
            gameTimerUI.Show();
            startingUI.SetActive(false);
            currentTime += Time.deltaTime;
            gameTimerUI?.SetProgress(currentTime / gameTime);
            if (currentTime >= gameTime)
            {
                gameState = GameState.Finished;
            }
        }

        if (gameState == GameState.Finished)
        {
            if (CompareRecipes())
            {
                gameWinUI.gameObject.SetActive(true);
                gameWinUI.Show();
                SoundManager.Instance.StopSoundtrack();
                if (!playSoundOneTime) return;
                SoundManager.Instance.PlayGameWin();
                playSoundOneTime = false;

            }
            else
            {
                gameLoseUI.gameObject.SetActive(true);
                gameLoseUI.Show();
                SoundManager.Instance.StopSoundtrack();
                if(!playSoundOneTime) return;
                SoundManager.Instance.PlayGameLose();
                playSoundOneTime = false;
            }
        }
        
    }
   

   

    private void GenerateRecipes()
    {
        for (int i = 0; i < breakfastRecipeCount; i++)
        {
            KitchenItemSO toBeAddedRecipe = generationList[Random.Range(0, generationList.Count)];
            generatedRecipes.Add(toBeAddedRecipe);
            EggDuplicateCheck(toBeAddedRecipe);
            generationList.Remove(toBeAddedRecipe);
        }
    }

    private void EggDuplicateCheck(KitchenItemSO item)
    {
        if (item == boiledEggOneCompleteSO_Ref)
        {
            generationList.Remove(boiledEggTwoCompleteSO_Ref);
        }

        if (item == boiledEggTwoCompleteSO_Ref)
        {
            generationList.Remove(boiledEggOneCompleteSO_Ref);
        }
    }

    private bool CompareRecipes()
    {
        // We compare the playerMadeRecipes with the game Recipes that the player should have made
        return playerMadeRecipes.ToHashSet().SetEquals(generatedRecipes.ToHashSet());
    }

    public GameState GetGameState()
    {
        return gameState;   
    }

    public void SetGameState(GameState state)
    {
        gameState = state;   
    }

    public List<KitchenItemSO> GetGeneratedRecipes()
    {
        return generatedRecipes;  
    }
    
    public void AddPlayerMadeRecipe(KitchenItemSO item)
    {
        playerMadeRecipes.Add(item);
    }
    
    public void RemovePlayerMadeRecipe(KitchenItemSO item)
    {
        playerMadeRecipes.Remove(item);
    }

    public List<KitchenItemSO> GetPlayerMadeRecipes()
    {
        return playerMadeRecipes; 
    }

    private System.Collections.IEnumerator GenerateRecipesDelayed(float time)
    {
        yield return new WaitForSeconds(time);
        GenerateRecipes();
        OnRecipesGenerated?.Invoke(this, EventArgs.Empty); // event for the UI(Task Container) to update the recipes
    }

    public void SetUnpausable(bool value)
    {
        isUnpausable = value;
    }
    
    public bool IsUnpausable()
    {
        return isUnpausable;
    }


    private void OnDestroy()
    {
        GameInput.Instance.OnPausePerformed -= GameInput_OnPausePerformed;
    }
}
