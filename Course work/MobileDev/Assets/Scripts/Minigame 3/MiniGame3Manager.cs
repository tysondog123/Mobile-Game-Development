using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class MiniGame3Manager : MiniGameManager
{
    public GridManager gridManager;
    public ComponentInventory ComponentInventory;
    public productionManger productionManger;
    public bool Remove;
    int Score;
    [SerializeField]
    int GoalScore;
    public int SelectedLevel;
    public MG3Level[] Level;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        SelectedLevel = FindFirstObjectByType<GameSaveManager>().data.MG3LevelUnlock;
        gridManager.level = Level[SelectedLevel];
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        InputController inputController = FindFirstObjectByType<InputController>();
        inputController.manager3 = this;
        inputController.SetMiniGameState(3);
        ComponentInventory.numberInInventory = Level[SelectedLevel].amountOfComponentsAvalible;
        ComponentInventory.setup();
        GoalScore = Level[SelectedLevel].scoreToWin;
    }

    // Update is called once per frame
    public void SelectComponent(int UID)
    {
        ComponentInventory.ChangeSelected(UID);
    }
    public  void Tap(Touch touch)
    {
        if (!productionManger.productionActive)
        {
            Vector2 input = Camera.main.ScreenToWorldPoint(touch.screenPosition);
            Vector2 pos = new Vector2(Mathf.RoundToInt(input.x), Mathf.RoundToInt(input.y));
            if (touch.phase == TouchPhase.Began && pos.x <= gridManager.GetGridSize().x - 1 && pos.x >= 0 && pos.y <= gridManager.GetGridSize().y - 1 && pos.y >= 0)
            {
                Debug.Log("Tap");
                gridManager.PressGridSlot(pos);
            }
        }
    }
    public bool GainScore()
    {
        Score++;
        if (Score >= GoalScore)
        {
            FindFirstObjectByType<GameSaveManager>().data.MG3LevelUnlock = SelectedLevel + 1;
            FinishLevel(true);
            Handheld.Vibrate();
            return true;
        }
        return false;
    }
    public void SetRemove(bool state)
    {
        Remove = state;
    }

    
}
