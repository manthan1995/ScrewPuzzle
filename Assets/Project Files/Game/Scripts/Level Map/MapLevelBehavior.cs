using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScrewPuzzle.Map
{
    public class MapLevelBehavior : MapLevelAbstractBehavior
    {
        [SerializeField] Image innerCircle;
        [SerializeField] Image lineImage;
        [Space]
        [SerializeField] Color reachedText;
        [SerializeField] Color reachedCircle;
        [Space]
        [SerializeField] Color openedText;
        [SerializeField] Color openedCircle;
        [Space]
        [SerializeField] Color closedText;
        [SerializeField] Color closedCircle;

        [Space]
        [SerializeField] Sprite lockImage;
        [SerializeField] Sprite completeImage;
        [SerializeField] Sprite brownImage;

        [SerializeField] GameObject animationObj;

        protected override void InitOpen()
        {
            levelNumber.color = openedText;
            innerCircle.color = openedCircle;
            innerCircle.sprite = completeImage;
            levelNumber.gameObject.SetActive(false);
            button.gameObject.SetActive(true);
            animationObj.SetActive(false);
        }

        protected override void InitClose() 
        {
            levelNumber.color = closedText;
            innerCircle.color = closedCircle;
            innerCircle.sprite = lockImage;
            lineImage.sprite = brownImage;
            button.gameObject.SetActive(false);
            animationObj.SetActive(false);
        }

        protected override void InitCurrent()
        {
            levelNumber.color = reachedText;
            innerCircle.color = reachedCircle;
            animationObj.SetActive(true);
            button.gameObject.SetActive(true);
        }
    }
}