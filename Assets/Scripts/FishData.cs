using UnityEngine;

namespace MyGame.Fishing
{
    [CreateAssetMenu(fileName = "NewFishData", menuName = "Fishing/Fish Data", order = 1)]
    public class FishData : ScriptableObject
    {
        [Header("Basic Info")]
        public string fishName = "Unknown Fish";
        [TextArea] public string description;
        public Sprite icon;
        public GameObject modelPrefab;

        [Header("Gameplay Stats")]
        public FishingMode preferredMode = FishingMode.ReversePull; // Idea 2

        [Range(0f, 100f)]
        public float baseDifficulty = 10f;       // 물고기 저항력 (이동 속도)
        
        [Range(10f, 500f)]
        public float baseStamina = 100f;         // 채워야 하는 게이지 총량 (이제 체력이 아니라 목표치)

        [Header("Idea 2 Specific")]
        [Range(1, 10)]
        public int maxLives = 3;                 // [추가] 기회 (실수 허용 횟수)

        [Header("Reward")]
        public int sellingPrice = 10;
        public int experience = 5;
    }
}