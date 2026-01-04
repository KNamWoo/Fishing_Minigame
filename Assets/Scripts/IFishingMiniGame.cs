using UnityEngine;

namespace MyGame.Fishing
{
    public interface IFishingMiniGame
    {
        // [수정] float rodPower -> FishingRodData rod 변경
        void Setup(FishData fish, FishingRodData rod);

        GameResult GameUpdate();
        float GetUIProgress();
        
        // [추가] 현재 스윗 스팟의 크기 비율 (0.0 ~ 1.0)을 반환 (UI 표시용)
        float GetSweetSpotSizeUI(); 

        void Cleanup();
    }
}