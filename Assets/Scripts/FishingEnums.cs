using UnityEngine;

namespace MyGame.Fishing
{
    // 낚시의 진행 상태를 나타내는 열거형
    public enum FishingState
    {
        Idle,       // 낚시 시작 전, 대기 상태
        Casting,    // 찌를 던지는 중 (게이지 조절 등)
        Waiting,    // 찌가 물에 닿고 입질을 기다리는 상태
        Bite,       // 입질이 옴! (미니게임 진입 직전, ! 표시 등)
        Reeling,    // 릴을 감는 중 (미니게임 진행 상태)
        Success,    // 물고기 잡기 성공
        Fail        // 놓침 (줄 끊어짐, 시간 초과 등)
    }

    // 물고기별로 어떤 미니게임을 사용할지 결정
    public enum FishingMode
    {
        BarChase,       // Idea 1: 스타듀밸리 스타일 (추적)
        ReversePull,    // Idea 2: 반대 방향으로 당기기
        VisualTiming,   // Idea 3: 동물의 숲 + 타이밍/스태미나
        RadialBattle    // Idea 4: 360도 텐션 배틀 (하드코어)
    }

    // 미니게임의 매 프레임 결과를 반환
    public enum GameResult
    {
        Running,    // 게임 계속 진행 중
        Success,    // 성공적으로 잡음
        Fail        // 실패함
    }
}