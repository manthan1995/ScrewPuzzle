using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace ScrewPuzzle
{
    public class DailyRewardManager : MonoBehaviour
    {
        [SerializeField]
        public GameObject dailyRewardPanel; // Drag your Daily Reward UI panel here
        public Button collectButton;
        public Button closedButton;
        public GameObject[] dayPanels; // Assign 7 panel objects for Day 1 to Day 7
        public GameObject[] disableButton;
        public Image[] dayBg;
        public Sprite claimedSprite;   // Tick or highlighted background sprite
        public Sprite defaultSprite;
        public Sprite currentDaySprite;

        private int currentDay;
        private const string LastClaimDateKey = "LastClaimDate";
        private const string CurrentDayKey = "CurrentDay";

        void Start()
        {
            //bool isNewDay = CheckForNewDay();

            //if (isNewDay)
            //{
            //    dailyRewardPanel.SetActive(true);
            //}
            //else
            //{
            //    dailyRewardPanel.SetActive(false); // Optionally keep it hidden
            //}
            LoadRewardState();
            UpdateUI();
            collectButton.onClick.AddListener(CollectReward);
            closedButton.onClick.AddListener(OnClosedButton);
        }

        


        void LoadRewardState()
        {
            if (PlayerPrefs.HasKey(LastClaimDateKey))
            {
                DateTime lastClaimDate = DateTime.Parse(PlayerPrefs.GetString(LastClaimDateKey));
                if (lastClaimDate.Date < DateTime.Now.Date)
                {
                    currentDay = PlayerPrefs.GetInt(CurrentDayKey, 0);
                    currentDay = (currentDay + 1) % 7;
                }
                else
                {
                    currentDay = PlayerPrefs.GetInt(CurrentDayKey, 0);
                    collectButton.interactable = false;
                }
            }
            else
            {
                currentDay = 0;
            }
        }

        void UpdateUI()
        {
            for (int i = 0; i < dayPanels.Length; i++)
            {
                
                if (i < currentDay)
                {
                    dayPanels[i].SetActive(true);
                    disableButton[i].SetActive(false);
                    dayBg[i].sprite = claimedSprite;
                }
                else if(i== currentDay)
                {
                    dayBg[i].sprite = currentDaySprite;
                }
                else
                {
                    dayPanels[i].SetActive(false);
                    disableButton[i].SetActive(true);
                    if(i != 6)
                    {
                        dayBg[i].sprite = defaultSprite;
                    }
                   
                }
            }
        }

        void CollectReward()
        {
            Debug.Log($"Collected Day {currentDay + 1} reward!");
            AudioController.PlaySound(AudioController.AudioClips.buttonSound);
            // TODO: Give reward based on currentDay
            switch (currentDay)
            {
                
                case 1:
                    CurrencyController.Add(CurrencyType.Coins, 10);
                    break;

                case 2:
                    CurrencyController.Add(CurrencyType.Coins, 20); // Example: open spin popup or reward a spin token
                    break;

                case 3:
                    CurrencyController.Add(CurrencyType.Coins, 30);
                    break;

                case 4:
                    CurrencyController.Add(CurrencyType.Coins, 40);
                    break;

                case 5:
                    PUController.AddPowerUp(PUType.DestroyPlank, 1);
                    break;

                case 6:
                    CurrencyController.Add(CurrencyType.Coins, 50);
                    break;
                case 7:
                    CurrencyController.Add(CurrencyType.Coins, 50);
                    PUController.AddPowerUp(PUType.DestroyPlank, 1);
                    PUController.AddPowerUp(PUType.AddExtraHole, 1);
                    break;
            }


            PlayerPrefs.SetString(LastClaimDateKey, DateTime.Now.ToString());
            PlayerPrefs.SetInt(CurrentDayKey, currentDay);
            collectButton.interactable = false;

            UpdateUI();
           
            dailyRewardPanel.SetActive(false);
        }

        bool CheckForNewDay()
        {
            if (PlayerPrefs.HasKey(LastClaimDateKey))
            {
                DateTime lastClaimDate = DateTime.Parse(PlayerPrefs.GetString(LastClaimDateKey));
                return lastClaimDate.Date < DateTime.Now.Date;
            }
            else
            {
                return true; // First-time user
            }
        }

        public void OnClosedButton()
        {
            AudioController.PlaySound(AudioController.AudioClips.buttonSound);
            dailyRewardPanel.SetActive(false);
        }
    }
}
