using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    [System.Serializable]
    public class StageData
    {
        [SerializeField, LevelEditorSetting] List<HoleData> holePositions;
        public List<HoleData> HolePositions => holePositions;

        [SerializeField, LevelEditorSetting] List<PlankLevelData> planksData;
        public List<PlankLevelData> PlanksData => planksData;

        [SerializeField] FloatToggle timerOverride;
        public bool TimerOverrideEnabled => timerOverride.Enabled;
        public float TimerOverride => timerOverride.Handle(0);
    }
}
