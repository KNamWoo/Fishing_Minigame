using UnityEngine;

namespace MyGame.Fishing
{
    [CreateAssetMenu(fileName = "NewRodData", menuName = "Fishing/Rod Data", order = 2)]
    public class FishingRodData : ScriptableObject
    {
        [Header("Basic Info")]
        public string rodName = "보급형 낚싯대";
        public Sprite icon;

        [Header("Physics Stats")]
        [Tooltip("당기는 힘 (가속도)")]
        [Range(10f, 200f)]
        public float power = 30f; 

        [Tooltip("낚싯대의 묵직함 (물고기 저항을 얼마나 상쇄하는가 - 마찰력 보정)")]
        [Range(1.0f, 5.0f)]
        public float dragPower = 2.0f; // 높을수록 물고기가 빨리 지침(속도가 빨리 줄어듦)

        [Tooltip("집중력 (스윗 스팟 크기)")]
        [Range(0.1f, 0.5f)]
        public float focus = 0.15f;

        [Header("Defense Stats")]
        public bool hasDefenseMode = true;

        [Tooltip("안정성: 물고기 난이도보다 높으면 브레이크가 절대 고장나지 않음")]
        [Range(0f, 150f)]
        public float stability = 30f; 
        
        // [참고 세팅값]
        // 낡은 낚싯대: Power 15, Drag 1.0, Focus 0.1, Stability 10
        // 전설 낚싯대: Power 120, Drag 4.0, Focus 0.35, Stability 100
    }
}