using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScrewPuzzle
{
    public class ReplayPopupBehavior : MonoBehaviour, IPopupWindow
    {
        [SerializeField] Canvas canvas;
        [SerializeField] Image fadeImage;
        [SerializeField] RectTransform panel;
        [SerializeField] Button adButton;
        [SerializeField] Button coinsButton;
        [SerializeField] Text coinsText;
        [SerializeField] Button exitButton;

        public bool IsOpened => canvas.enabled;

        public void Awake()
        {
            adButton.onClick.AddListener(OnAdsButtonClicked);
            coinsButton.onClick.AddListener(OnCoinsButtonClicked);
            exitButton.onClick.AddListener(Hide);
        }

        public void Show()
        {
            canvas.enabled = true;
            fadeImage.SetAlpha(0);
            fadeImage.DOFade(0.3f, 0.3f);
            panel.anchoredPosition = Vector2.down * 2000;
            panel.DOAnchoredPosition(Vector2.zero, 0.3f).SetEasing(Ease.Type.SineOut);

            coinsText.text = GameController.Data.ReplayStageCost.ToString();

            if (GameController.Data.GameplayTimerEnabled) LevelController.GameplayTimer.Pause();

            UIController.OnPopupWindowOpened(this);
        }

        public void Hide()
        {
            fadeImage.DOFade(0, 0.3f);
            panel.DOAnchoredPosition(Vector2.down * 2000, 0.3f).SetEasing(Ease.Type.SineIn).OnComplete(() =>
            {
                canvas.enabled = false;

                if (GameController.Data.GameplayTimerEnabled) LevelController.GameplayTimer.Resume();
            });

            UIController.OnPopupWindowClosed(this);
        }

        private void OnAdsButtonClicked()
        {
            AudioController.PlaySound(AudioController.AudioClips.buttonSound);

            AdsManager.ShowRewardBasedVideo((bool success) =>
            {
                if (success)
                {
                    Hide();

                    GameController.ReplayStage();
                }
            });
        }

        private void OnCoinsButtonClicked()
        {
            AudioController.PlaySound(AudioController.AudioClips.buttonSound);

            if (CurrencyController.Get(CurrencyType.Coins) >= GameController.Data.ReplayStageCost)
            {
                CurrencyController.Substract(CurrencyType.Coins, GameController.Data.ReplayStageCost);

                Hide();

                GameController.ReplayStage();
            }
        }
    }
}
