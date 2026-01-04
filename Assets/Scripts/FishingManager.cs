using UnityEngine;
using UnityEngine.UI; 
using UnityEngine.InputSystem;
using TMPro; 

namespace MyGame.Fishing
{
    public class FishingManager : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private FishData testFish; 
        [SerializeField] private FishingRodData currentRod;

        [Header("UI References")]
        [SerializeField] private Slider positionSlider; 
        [SerializeField] private Slider staminaSlider;  
        [SerializeField] private RectTransform sweetSpotImage; 
        [SerializeField] private TMP_Text stateText;    
        [SerializeField] private TMP_Text directionText;

        [Header("Debug")]
        [SerializeField] private float debugFishPosition; 
        [SerializeField] private int debugLives; 

        private IFishingMiniGame currentMiniGame;
        private FishingState currentState = FishingState.Idle;

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.xKey.wasPressedThisFrame)
            {
                if (currentState == FishingState.Idle) StartFishing();
            }

            if (currentState == FishingState.Reeling && currentMiniGame != null)
            {
                GameResult result = currentMiniGame.GameUpdate();
                UpdateUI();

                debugFishPosition = currentMiniGame.GetUIProgress(); 
                if (currentMiniGame is ReversePullMiniGame reverseGame)
                {
                    debugLives = reverseGame.GetCurrentLives();
                }

                if (result == GameResult.Success) EndFishing(true);
                else if (result == GameResult.Fail) EndFishing(false);
            }
        }

        private void StartFishing()
        {
            if(testFish == null || currentRod == null) 
            {
                Debug.LogError("장비 챙겨오라니까!");
                return;
            }
            
            currentMiniGame = new ReversePullMiniGame();
            currentMiniGame.Setup(testFish, currentRod);
            UpdateSweetSpotVisual();
            currentState = FishingState.Reeling;
        }

        private void UpdateSweetSpotVisual()
        {
            if (sweetSpotImage == null) return;
            float rangeRatio = currentMiniGame.GetSweetSpotSizeUI();
            float halfWidth = rangeRatio / 2f; 
            sweetSpotImage.anchorMin = new Vector2(0.5f - halfWidth, 0f); 
            sweetSpotImage.anchorMax = new Vector2(0.5f + halfWidth, 1f);
            sweetSpotImage.offsetMin = Vector2.zero; 
            sweetSpotImage.offsetMax = Vector2.zero;
        }

        private void EndFishing(bool isSuccess)
        {
            currentState = isSuccess ? FishingState.Success : FishingState.Fail;
            if(stateText) stateText.text = isSuccess ? "CATCH SUCCESS!" : "ESCAPED...";
            
            currentMiniGame.Cleanup();
            currentMiniGame = null;

            Invoke(nameof(ResetState), 2.0f);
        }

        private void ResetState()
        {
            currentState = FishingState.Idle;
            if(stateText) stateText.text = "Press 'X' to Start Fishing";
            if(positionSlider) positionSlider.value = 0.5f; 
            if(staminaSlider) staminaSlider.value = 0f;
            
            if(sweetSpotImage) sweetSpotImage.anchorMin = new Vector2(0.5f, 0f);
            if(sweetSpotImage) sweetSpotImage.anchorMax = new Vector2(0.5f, 0f);
            
            if(directionText) directionText.text = "";
        }

        private void UpdateUI()
        {
            if (currentMiniGame is ReversePullMiniGame reverseGame)
            {
                float normalizedPos = (reverseGame.GetUIProgress() + 1.0f) * 0.5f;
                if(positionSlider) positionSlider.value = normalizedPos;

                if(staminaSlider) staminaSlider.value = reverseGame.GetStaminaRatio();

                if(stateText)
                {
                    int lives = reverseGame.GetCurrentLives();
                    bool isDanger = reverseGame.IsOutOfBounds();
                    bool isBraking = reverseGame.IsBraking(); 
                    bool isBroken = reverseGame.IsBrakeBroken();

                    string statusMsg;
                    if (isBroken) statusMsg = "<color=red><b>[BRAKE BROKEN!!]</b></color>"; 
                    else if (isBraking) statusMsg = "<color=cyan>[HOLDING]</color>";
                    else if (isDanger) statusMsg = "<color=red>WARNING!!</color>";
                    else statusMsg = "Reeling...";

                    stateText.text = $"{statusMsg}\nLives: {lives}";
                }

                // [변경] 방향 텍스트 표시 (Idle 상태 처리)
                int dir = reverseGame.GetFishDirection();
                if(directionText)
                {
                    if (dir == 0)
                    {
                        directionText.text = "<color=yellow>Fish: [ IDLE ]</color>";
                    }
                    else
                    {
                        directionText.text = dir == 1 ? "Fish: RIGHT >>" : "Fish: << LEFT";
                        directionText.color = dir == 1 ? Color.red : Color.blue;
                    }
                }
            }
        }
    }
}