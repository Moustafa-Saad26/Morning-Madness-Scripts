using UnityEngine;

public class Microwave : PlaceholderFurniture
{
   
   public static Microwave Instance { get; private set; }
   
   [SerializeField] private ParticleSystem workingParticles;
   [SerializeField] private ParticleSystem finishedParticles;
   [SerializeField] private Light spotLight;
   [SerializeField] private KitchenItemSO breadSO;
   [SerializeField] private KitchenItemSO plateSO;
   [SerializeField] private GameObject helpUI;
   [SerializeField] private KitchenItemSO breadCompleteSO;
   [SerializeField] private ProgressBarUI proggressBarUI;
   [SerializeField] private GameObject arrowIcon;
   [SerializeField] private GameObject plateNeededUI;

   private enum State
   {
      Empty,
      hasBread,
      Working,
      Finished
   }
   
   private State state;
   [SerializeField] private float timerMax = 10f;
   private float timer;

   private new void Awake()
   {
      base.Awake();
      Instance = this;
   }
   private void Start()
   {
      proggressBarUI.Hide();
      plateNeededUI.SetActive(false);
      helpUI.SetActive(false);
      arrowIcon.SetActive(false);
      spotLight.enabled = false;
      state = State.Empty;
   }

   private void Update()
   {
      if (state == State.Working)
      {
         timer += Time.deltaTime;
         proggressBarUI.Show();
         proggressBarUI.SetProgress(timer / timerMax);
         if (timer >= timerMax)
         {
            finishedParticles.Play();
            SoundManager.Instance.PlayMicrowaveEnd(transform.position);
            timer = 0;
            proggressBarUI.Hide();
            workingParticles.Stop();
            plateNeededUI.SetActive(true);
            state = State.Finished;
         }

         if (state == State.Finished)
         {
            helpUI.SetActive(false);
         }
      }
   }
   public override void Interact(Player player)
   {
      // if player has bread we put it 
      // if player has plate and bread is inside we give the complete bread
      if (player.GetCurrentItemSO() == breadSO && currentItemSO == null)
      {
         player.PlayPickingAnimation();
         SetCurrentItem(breadSO, player.GetCurrentItemGO());
         player.ClearCurrentItem();
         SoundManager.Instance.PlayPickedUpSound(transform.position);
         arrowIcon.SetActive(false);
         helpUI.SetActive(true);
         state = State.hasBread;
         return;
      }

      if (player.GetCurrentItemSO() == plateSO && currentItemSO == breadSO)
      {
         player.PlayPickingAnimation();
         SoundManager.Instance.PlayPickedUpSound(transform.position);
         Destroy(currentItemGO);
         ClearCurrentItem();
         Destroy(player.GetCurrentItemGO());
         GameObject spawnedOutput = Instantiate(breadCompleteSO.GetVisualPrefab(), topPoint.transform.position, Quaternion.identity);
         player.SetCurrentItem(breadCompleteSO, spawnedOutput);
         spotLight.enabled = false;
         state = State.Empty;
         return;
      }
      SoundManager.Instance.PlayErrorSound(transform.position);
   }

   public override void InteractAlt(Player player)
   {
      // if the microwave has a bread taht is still not heated
      if (state == State.hasBread)
      {
         SoundManager.Instance.PlayMicrowaveStart(transform.position);
         SoundManager.Instance.PlayMicrowaveWorking(transform.position);
         workingParticles.Play();
         spotLight.enabled = true;
         helpUI.SetActive(false);
         state = State.Working;
      }
      SoundManager.Instance.PlayErrorSound(transform.position);
   }

   public void ShowArrowIcon()
   {
      arrowIcon.SetActive(true);
   }

   public override void Select()
   {
      base.Select();
      if (state == State.hasBread)
      {
         helpUI.SetActive(true);   
      }

      if (state == State.Finished)
      {
         plateNeededUI.SetActive(true);
      }
      
   }

   public override void DeSelect()
   {
      base.DeSelect();
      helpUI.SetActive(false);
      plateNeededUI.SetActive(false);
   }
   
}
