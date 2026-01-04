using UnityEngine;
using UnityEngine.InputSystem; 

namespace MyGame.Fishing
{
    [System.Serializable]
    public class ReversePullMiniGame : IFishingMiniGame
    {
        // --- 물리 변수 ---
        private float currentVelocity = 0f; 
        
        // --- 스탯 ---
        private float rodStability;      
        private float rodPower; // 순수 낚싯대 힘
        private float fishBaseDifficulty; // 물고기 기본 난이도 (Reference용)
        
        // --- 상태 변수 ---
        private float currentSweetSpotRange;
        private float targetProgress;    
        private float currentProgress;   
        private int currentLives;        
        private float currentFishPosition = 0f; 
        
        private float fishChangeTimer;   
        private float outOfBoundsTimer;
        
        private bool isBraking = false;
        private bool isBrakeBroken = false;
        private float brakeBrokenTimer = 0f;
        private bool canUseBrake;

        // [핵심] 물고기의 현재 "분노" 상태 (힘 배율)
        private float fishSurgeFactor = 1.0f; 

        // --- 상수 및 밸런스 ---
        private const float MAX_POS_LIMIT = 1.2f;      
        private const float SAFE_ZONE_LIMIT = 1.0f;
        private const float TERMINAL_VELOCITY = 2.5f; 
        private const float WATER_DRAG = 3.0f; 

        // [중요] UI 슬라이더 위에서의 힘 스케일링
        // 수치가 너무 크면 로켓처럼 날아가니까 적절히 줄여줌
        private const float FORCE_SCALAR = 0.02f; 

        public void Setup(FishData fish, FishingRodData rod)
        {
            this.fishBaseDifficulty = fish.baseDifficulty;
            this.rodPower = rod.power;
            this.rodStability = rod.stability;
            this.canUseBrake = rod.hasDefenseMode;

            // 1. 스윗 스팟 계산
            float stabilityDiff = rod.stability - fish.baseDifficulty;
            float difficultyPenalty = Mathf.Clamp01(fish.baseDifficulty / 200f);
            if (stabilityDiff >= 0) difficultyPenalty = 0f; 
            this.currentSweetSpotRange = Mathf.Max(0.1f, 0.2f + rod.focus - difficultyPenalty);

            // 2. 요구량(Stamina) 계산
            // 힘 차이가 많이 나면 게이지 요구량 증가
            float powerRatio = (rod.power > 0) ? (fish.baseDifficulty / rod.power) : 2.0f;
            float staminaMultiplier = (powerRatio > 1.0f) ? powerRatio : 1.0f;
            this.targetProgress = ((fish.baseStamina > 0) ? fish.baseStamina : 100f) * staminaMultiplier;

            // 초기화
            this.currentProgress = 0f;
            this.currentLives = fish.maxLives;
            this.currentFishPosition = 0f;
            this.currentVelocity = 0f;
            this.isBrakeBroken = false;
            this.fishSurgeFactor = 1.0f;
            
            SetNewFishPattern();

            Debug.Log($"[Setup] Fish Diff: {fishBaseDifficulty} vs Rod Power: {rodPower}");
        }

        public GameResult GameUpdate()
        {
            float dt = Time.deltaTime;

            HandleBrakeLogic(dt);
            UpdateFishAI(dt);
            ApplyPhysics(dt);

            return CheckGameRules(dt);
        }

        private void HandleBrakeLogic(float dt)
        {
            if (brakeBrokenTimer > 0)
            {
                brakeBrokenTimer -= dt;
                if (brakeBrokenTimer <= 0) isBrakeBroken = false;
            }

            if (canUseBrake && !isBrakeBroken && Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
            {
                isBraking = true;
                // 현재 물고기가 발악(Surge) 중이면 브레이크가 터질 확률 급증
                float currentFishPower = fishBaseDifficulty * fishSurgeFactor;
                float risk = Mathf.Max(0, currentFishPower * 1.5f - rodStability);
                
                if (risk > 0 && Random.value < (risk * 0.01f * dt))
                {
                    isBrakeBroken = true;
                    isBraking = false;
                    brakeBrokenTimer = 2.0f;
                    currentVelocity += Mathf.Sign(currentVelocity) * 1.5f; // 터지면 튕겨나감
                    Debug.LogWarning("BRAKE SHATTERED!");
                }
            }
            else
            {
                isBraking = false;
            }
        }

        private void UpdateFishAI(float dt)
        {
            fishChangeTimer -= dt;
            
            // [자연스러운 힘의 파동 구현]
            // Perlin Noise를 써서 힘이 0.8배 ~ 1.5배 사이로 꿀렁거리게 만듦
            // Time.time * 속도 -> 속도가 빠를수록 파동이 심함
            float noise = Mathf.PerlinNoise(Time.time * 2.0f, 0f); 
            // 0~1 값을 0.8 ~ 1.5로 매핑 (난이도가 높을수록 최대 1.8배까지 뜀)
            float maxSurge = 1.2f + (fishBaseDifficulty * 0.005f); // Diff 100이면 1.7배
            fishSurgeFactor = Mathf.Lerp(0.8f, maxSurge, noise);

            if (fishChangeTimer <= 0)
            {
                SetNewFishPattern();
            }
        }

        private int currentFishTargetDir = 1; // 물고기가 가고 싶은 방향

        private void SetNewFishPattern()
        {
            // 패턴 변경 (방향 전환)
            float rand = Random.value;
            
            if (rand < 0.2f) currentFishTargetDir = 0; // 정지
            else currentFishTargetDir = (Random.value > 0.5f) ? 1 : -1;

            fishChangeTimer = Random.Range(1.0f, 3.0f);
        }

        private void ApplyPhysics(float dt)
        {
            // [핵심 물리 로직 수정]
            
            // 1. 현재 물고기의 힘 계산 (난이도 * 서지 팩터)
            float currentFishPower = fishBaseDifficulty * fishSurgeFactor;
            
            // 2. 플레이어의 힘 계산
            float currentPlayerPower = isBraking ? (rodPower * 0.5f) : rodPower; 

            // 3. 입력 감지
            float input = 0f;
            if (Keyboard.current != null)
            {
                if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) input = -1f;
                else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) input = 1f;
            }

            // 4. 가속도(Force) 계산
            float netForce = 0f;

            // 물고기는 자기 방향으로 계속 가려고 함
            // 만약 정지(0) 상태면 힘을 거의 안 씀
            float fishForceVector = currentFishTargetDir * currentFishPower;
            
            if (input != 0)
            {
                // 플레이어가 반대 방향(제대로) 당길 때
                if (Mathf.Sign(input) != Mathf.Sign(currentFishTargetDir) && currentFishTargetDir != 0)
                {
                    // [경합 로직]
                    // 서로 반대 방향이면, 단순히 뺄셈을 하는 게 아니라 "힘의 우위"를 따짐.
                    
                    // 예: 물고기(150) vs 낚싯대(100) -> 물고기가 50만큼 이김 -> 물고기 방향으로 끌려감
                    // 예: 물고기(80) vs 낚싯대(100) -> 낚싯대가 20만큼 이김 -> 플레이어 쪽으로 끌려옴
                    
                    float powerDifference = currentPlayerPower - currentFishPower;
                    
                    // powerDifference가 양수면 당겨오고, 음수면 끌려감.
                    // 방향은 플레이어의 입력 방향(input) 기준.
                    // input이 -1(왼쪽 당기기)인데 difference가 -50이면, 실제론 +50(오른쪽)으로 힘이 작용
                    
                    netForce = input * powerDifference;
                }
                else if (currentFishTargetDir == 0)
                {
                    // 물고기가 멈춰있으면 플레이어 힘 그대로 적용 (꿀 타임)
                    netForce = input * currentPlayerPower;
                }
                else
                {
                    // 같은 방향(트롤링): 물고기 힘에 보탬이 됨 (조금만)
                    netForce = fishForceVector + (input * currentPlayerPower * 0.2f);
                }
            }
            else
            {
                // 플레이어가 아무것도 안 하면 물고기는 자기 힘대로 감
                netForce = fishForceVector;
            }

            // 브레이크 상태면 모든 물리적 변화(가속도)가 둔해짐 (저항 증가)
            if (isBraking) netForce *= 0.5f;

            // 5. 속도 적용 (UI 스케일링 적용)
            currentVelocity += netForce * FORCE_SCALAR * dt;

            // 6. 마찰력 (Drag) - 속도를 0으로 수렴시킴
            float drag = WATER_DRAG;
            if (isBraking) drag *= 2.0f; // 브레이크 시 저항 증가
            currentVelocity *= (1.0f - Mathf.Clamp01(drag * dt));

            // 7. 속도 제한
            currentVelocity = Mathf.Clamp(currentVelocity, -TERMINAL_VELOCITY, TERMINAL_VELOCITY);

            // 8. 이동
            currentFishPosition += currentVelocity * dt;

            // 벽 튕김
            if (currentFishPosition > MAX_POS_LIMIT) { currentFishPosition = MAX_POS_LIMIT; currentVelocity = -currentVelocity * 0.5f; }
            if (currentFishPosition < -MAX_POS_LIMIT) { currentFishPosition = -MAX_POS_LIMIT; currentVelocity = -currentVelocity * 0.5f; }
        }

        private GameResult CheckGameRules(float dt)
        {
            if (Mathf.Abs(currentFishPosition) > SAFE_ZONE_LIMIT)
            {
                outOfBoundsTimer += dt;
                if (outOfBoundsTimer >= 2.0f)
                {
                    currentLives--;
                    outOfBoundsTimer = 0f;
                    currentFishPosition = 0f; 
                    currentVelocity = 0f;
                }
            }
            else
            {
                outOfBoundsTimer = 0f;
            }

            if (Mathf.Abs(currentFishPosition) <= currentSweetSpotRange)
            {
                currentProgress += 20.0f * dt;
            }

            if (currentProgress >= targetProgress) return GameResult.Success;
            if (currentLives <= 0) return GameResult.Fail;

            return GameResult.Running;
        }

        // Getters
        public float GetUIProgress() => currentFishPosition;
        public float GetSweetSpotSizeUI() => currentSweetSpotRange; 
        public float GetStaminaRatio() => currentProgress / targetProgress;
        public int GetCurrentLives() => currentLives;
        
        // UI에는 물고기가 가려는 방향(TargetDir)을 보여줌
        public int GetFishDirection() => currentFishTargetDir;
        
        public bool IsOutOfBounds() => Mathf.Abs(currentFishPosition) > SAFE_ZONE_LIMIT;
        public bool IsBraking() => isBraking;
        public bool IsBrakeBroken() => isBrakeBroken;
        public void Cleanup() {}
    }
}