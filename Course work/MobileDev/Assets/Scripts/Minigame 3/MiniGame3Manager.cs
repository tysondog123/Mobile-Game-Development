using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using Unity.VisualScripting;

public class MiniGame3Manager : MonoBehaviour
{
    public GridManager gridManager;
    public ComponentInventory ComponentInventory;
<<<<<<< HEAD
    public productionManger productionManger;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
=======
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
>>>>>>> MG3/CourseWork
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        InputController inputController = FindFirstObjectByType<InputController>();
        inputController.manager3 = this;
        inputController.SetMiniGameState(3);
<<<<<<< HEAD
=======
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
>>>>>>> MG3/CourseWork
    }

    // Update is called once per frame
    public void SelectComponent(int UID)
    {
<<<<<<< HEAD
=======
<<<<<<< Updated upstream
        
=======
>>>>>>> MG3/CourseWork
        ComponentInventory.ChangeSelected(UID);
    }
    public  void Tap(Touch touch)
    {
<<<<<<< HEAD
        if (!productionManger.productionActive)
        {
            Vector2 input = Camera.main.ScreenToWorldPoint(touch.screenPosition);
            Vector2 pos = new Vector2(Mathf.RoundToInt(input.x), Mathf.RoundToInt(input.y));
            if (touch.phase == TouchPhase.Began && pos.x <= gridManager.GetGridSize().x - 1 && pos.x >= 0 && pos.y <= gridManager.GetGridSize().y - 1 && pos.y >= 0)
            {
                Debug.Log("Tap");
                gridManager.AddItem(pos);
            }
        }
=======
        Vector2 input = Camera.main.ScreenToWorldPoint(touch.screenPosition);
        Vector2 pos = new Vector2(Mathf.RoundToInt(input.x), Mathf.RoundToInt(input.y));
        if (touch.phase == TouchPhase.Began && pos.x <= gridManager.GetGridSize().x - 1 && pos.x >= 0 && pos.y <= gridManager.GetGridSize().y - 1 && pos.y >= 0)
        {
            Debug.Log("Tap");
            gridManager.PressGridSlot(pos);
        }
>>>>>>> Stashed changes
>>>>>>> MG3/CourseWork
    }
}
