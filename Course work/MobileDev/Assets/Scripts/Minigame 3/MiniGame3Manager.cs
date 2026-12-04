using UnityEngine;

public class MiniGame3Manager : MonoBehaviour
{
    public GridManager gridManager;
    public ComponentInventory ComponentInventory;
<<<<<<< Updated upstream
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

=======
    public productionManger productionManger;
    public bool Remove;
    int Score;
    [SerializeField]
    int GoalScore;
    public MG3Level[] SelectedLevel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        InputController inputController = FindFirstObjectByType<InputController>();
        inputController.manager3 = this;
        inputController.SetMiniGameState(3);
        ComponentInventory.numberInInventory = SelectedLevel[0].amountOfComponentsAvalible;
        ComponentInventory.setup();
    }
    public void GainScore()
    {
        Score++;
        if(Score>= GoalScore)
        {
            Debug.Log("win");
        }
    }
    public void SetRemove(bool state)
    {
        Remove = state;
>>>>>>> Stashed changes
    }

    // Update is called once per frame
    void Update()
    {
<<<<<<< Updated upstream
        
=======
        ComponentInventory.ChangeSelected(UID);
    }
    public  void Tap(Touch touch)
    {
        Vector2 input = Camera.main.ScreenToWorldPoint(touch.screenPosition);
        Vector2 pos = new Vector2(Mathf.RoundToInt(input.x), Mathf.RoundToInt(input.y));
        if (touch.phase == TouchPhase.Began && pos.x <= gridManager.GetGridSize().x - 1 && pos.x >= 0 && pos.y <= gridManager.GetGridSize().y - 1 && pos.y >= 0)
        {
            Debug.Log("Tap");
            gridManager.PressGridSlot(pos);
        }
>>>>>>> Stashed changes
    }
}
