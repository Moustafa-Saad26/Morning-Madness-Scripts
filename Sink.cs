using UnityEngine;

public class Sink : KitchenFurniture
{
    public static Sink Instance { get; private set; }
    
    [SerializeField] private ParticleSystem waterParticles;
    [SerializeField] private KitchenItemSO cupSO;
    [SerializeField] private KitchenItemSO cupCompleteSO;
    [SerializeField] private ProgressBarUI progressBarUI;
    [SerializeField] private GameObject arrowIcon;

    [SerializeField] private float fillTime = 5;
    private float fillTimer;
    private bool startFilling = false;
    
    private AudioSource audioSource;

    private new void Awake()
    {
        base.Awake();
        Instance = this;
    }
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        arrowIcon.SetActive(false);
        progressBarUI.Hide();
        waterParticles.Stop();
    }

    private void Update()
    {
        if (startFilling)
        {
            fillTimer += Time.deltaTime;
            progressBarUI.Show();
            progressBarUI.SetProgress(fillTimer / fillTime);
            if (fillTimer >= fillTime)
            {
                startFilling = false;
                progressBarUI.Hide();
                fillTimer = 0;
            }
        }
    }
    
    public override void Interact(Player player)
    {
        // if player is holding a cup we play animation and wait for 5 seconds and give the cup complete
        if (player.GetCurrentItemSO() == cupSO)
        {
            arrowIcon.SetActive(false);
            StartCoroutine(FillCup(fillTime));
            return;
        }
        SoundManager.Instance.PlayErrorSound(transform.position);
    }

    private System.Collections.IEnumerator FillCup(float time)
    {
        startFilling = true;
        GameInput.Instance.DisablePlayerInput();
        waterParticles.Play();
        SoundManager.Instance.PlayFillWaterCup(audioSource);
        yield return new WaitForSeconds(time);
        SoundManager.Instance.StopFillWaterCup(audioSource);
        waterParticles.Stop();
        SoundManager.Instance.PlayPickedUpSound(transform.position);
        Destroy(Player.Instance.GetCurrentItemGO());
        GameObject spawnedItem = Instantiate(cupCompleteSO.GetVisualPrefab(), Player.Instance.GetPlayerHoldPoint().position, Quaternion.identity);
        Player.Instance.SetCurrentItem(cupCompleteSO, spawnedItem);
        GameInput.Instance.EnablePlayerInput();
    }
    
    public void ShowIcon()
    {
        arrowIcon.SetActive(true);
    }
   
}
