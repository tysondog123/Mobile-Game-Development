using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.PlayerSettings;

public class GridManager : MonoBehaviour
{
    enum PressState 
    {
        Remove =0,
        Rotate = 1,
        Add = 2,
        select= 3
    }
    PressState currentPressState = PressState.select;

    MiniGame3Manager manager;
    GameObject[][] grid;
    GameObject[] obsticals;
    List<GameObject> components = new List<GameObject>();
    [SerializeField]
    Vector2 gridSize;

    [SerializeField]
    GameObject temp;
    public MG3Level level;
    GameObject selected;
    [SerializeField]
    TextMeshProUGUI PriorityText;
    public List<GameObject> GetList()
    {
        return components;
    }
    void Start()
    {
        manager = FindFirstObjectByType<MiniGame3Manager>();
        setup();
    }
    public Vector2 GetGridSize()
    {
        return gridSize;
    }
    public void UpdatePressState(int state)
    {
        switch(state)
        {
            default:
                currentPressState = PressState.select;
                break;
            case 0:
                currentPressState = PressState.Add;
                break;
            case 1:
                currentPressState = PressState.Rotate;
                break;
            case 2:
                currentPressState = PressState.Remove;
                break;
            case 3:
                currentPressState = PressState.select;
                break;
        }

    }
    void Update()
    {
        
    }
    public int setup()
    {
        grid = new GameObject[(int)gridSize.x][];
        for (int i = 0; i < grid.Length; i++)
        {
            grid[i] = new GameObject[(int)gridSize.y];
        }

        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                Instantiate(temp, new Vector2(i, j), Quaternion.identity, gameObject.transform);
            }
        }
        ResourceSpawner spawner = addItemToGrid(level.startPos, level.Start).GetComponent<ResourceSpawner>();
        spawner.setHandDirection(level.startDirection);
        spawner.spawnDelay = level.ResourceDelay;
        addItemToGrid(level.endPos, level.end);
        for (int i = 0; i < level.barrierPositions.Length; i++)
        {
            addItemToGrid(level.barrierPositions[i], level.Barrier);
        }
        return 0;
    }
    public GameObject addItemToGrid(Vector2 pos, GameObject toSpawn)
    {
        if (grid[(int)pos.x][(int)pos.y] == null && toSpawn!=null)
        {
            GameObject spawned = Instantiate(toSpawn, pos, Quaternion.identity);
            grid[(int)pos.x][(int)pos.y] = spawned;
            components.Add(spawned);
            if (spawned.GetComponent<Component>() != null)
            {
                spawned.GetComponent<Component>().gridManager = this;
                if (spawned.GetComponent<Component>().GetUID() > 0)
                {
                    manager.ComponentInventory.RemoveFromInventory(spawned.GetComponent<Component>().GetUID());
                }
            }
            return spawned;
        }
        else if(grid[(int)pos.x][(int)pos.y].CompareTag("Resource"))
        {
            manager.FinishLevel(false);
        }
        return null;
    }
    public int RemoveItemFromGrid(Vector2 Index)
    {
        GameObject toDestory = grid[(int)Index.x][(int)Index.y];
        grid[(int)Index.x][(int)Index.y] = null;
        components.Remove(toDestory);
        if (toDestory.GetComponent<Component>() != null)
        {
            manager.ComponentInventory.AddToInventory(toDestory.GetComponent<Component>().GetUID());
        }
        Destroy(toDestory);
        return 0;
    }
    public bool CheckPosition(Vector2 pos)
    {
        return grid[(int)pos.x][(int)pos.y] == null;
    }
    public GameObject GetObjectAtIndex(Vector2 Index)
    {
        Debug.Log(Index);
        if (grid[(int)Index.x][(int)Index.y] == null)
        {
            return null;
        }
        else
        {
            return grid[(int)Index.x][(int)Index.y];
        }
    }
    public bool OutOfBounds(Vector2 GoalIndex)
    {
        if(GoalIndex.x> gridSize.x-1 || GoalIndex.x < 0 || GoalIndex.y > gridSize.y-1 || GoalIndex.y < 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public int MoveOnGrid(Vector2 CurrentIndex,Vector2 GoalIndex)
    {
        if (!OutOfBounds(GoalIndex))
        {
            if (grid[(int)CurrentIndex.x][(int)CurrentIndex.y] == null)
            {
                return 1;
            }
            GameObject Move = grid[(int)CurrentIndex.x][(int)CurrentIndex.y];
            bool canMove = Move.GetComponent<Component>() != null ? Move.GetComponent<Component>().canBeMoved : true;
            if (grid[(int)GoalIndex.x][(int)GoalIndex.y] == null)
            {
                if (canMove)
                {

                    Move.transform.position = GoalIndex;
                    grid[(int)GoalIndex.x][(int)GoalIndex.y] = Move;
                    grid[(int)CurrentIndex.x][(int)CurrentIndex.y] = null;
                    return 0;
                }
            }
            else if (grid[(int)GoalIndex.x][(int)GoalIndex.y].CompareTag("ResourceGoal")
                && grid[(int)CurrentIndex.x][(int)CurrentIndex.y].CompareTag("Resource"))
            {
                RemoveItemFromGrid(CurrentIndex);
                manager.productionManger.continueProduction =!(manager.GainScore());
            }
        }
        return 1;
    }
    public int PressGridSlot(Vector2 Position)
    {
        if (!manager.productionManger.productionActive)
        {
            Vector2 pos = new Vector2((int)Position.x, (int)Position.y);
            switch (currentPressState)
            {
                case PressState.Add:
                    if (addItemToGrid(pos, manager.ComponentInventory.GetSelected()) != null && !(manager.ComponentInventory.CheckAmountOfCurrent()))
                    {
                        Debug.Log("de-Select");
                        UpdatePressState(3);
                        manager.ComponentInventory.clearSelected();
                    }
                    break;
                case PressState.Rotate:
                    if (grid[(int)pos.x][(int)pos.y] != null)
                    {
                        if (grid[(int)pos.x][(int)pos.y].GetComponent<Component>().canBeMoved)
                        {
                            grid[(int)pos.x][(int)pos.y].GetComponent<Component>().RoateHand(true);
                        }
                    }
                    break;
                case PressState.Remove:
                    if (grid[(int)pos.x][(int)pos.y] != null)
                    {
                        RemoveItemFromGrid(pos);
                    }
                    break;
                case PressState.select:
                    if (grid[(int)pos.x][(int)pos.y].GetComponent<Component>())
                    {
                        if (grid[(int)pos.x][(int)pos.y].GetComponent<Component>().canBeMoved)
                        {
                            selected = grid[(int)pos.x][(int)pos.y];
                            PriorityText.text = $"{selected.GetComponent<Component>().priorityOrder}";
                            Debug.Log(grid[(int)pos.x][(int)pos.y]);
                        }
                    }
                    break;

            }
        }

        return 0;
    }
    public void ChangePriority(int change)
    {
        if (currentPressState == PressState.select && selected != null && !manager.productionManger.productionActive)
        {
            Component selectedComponent = selected.GetComponent<Component>();
            selectedComponent.priorityOrder = selectedComponent.priorityOrder + change >-1 && selectedComponent.priorityOrder + change < 21 ? selected.GetComponent<Component>().priorityOrder +=change: selected.GetComponent<Component>().priorityOrder;
            PriorityText.text =$"{selected.GetComponent<Component>().priorityOrder}";
        }
    }
}
