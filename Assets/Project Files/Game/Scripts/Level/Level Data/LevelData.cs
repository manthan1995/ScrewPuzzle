using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    [System.Serializable]
    public class LevelData : ScriptableObject
    {
        [SerializeField, LevelEditorSetting] List<StageData> stages;
        public List<StageData> Stages => stages;

        
        [SerializeField, HideInInspector, LevelEditorSetting] int invalidStageIndex; //Level editor cached validation
        [SerializeField, HideInInspector, LevelEditorSetting] int presentHolesCount; //Level editor cached validation
        [SerializeField, HideInInspector, LevelEditorSetting] int requiredHolesCount; //Level editor cached validation

        [SerializeField] bool useInRandomizer = true;
        public bool UseInRandomizer => useInRandomizer;

        [SerializeField] IntToggle overrideLevelReward;
        public IntToggle OverrideLevelReward => overrideLevelReward;

        [SerializeField] PUPrice[] powerUpsReward;
        public PUPrice[] PowerUpsReward => powerUpsReward;
    }
}