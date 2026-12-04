using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class GridManager : MonoBehaviour
{
    MiniGame3Manager manager;
    GameObject[][] grid;
    GameObject[] obsticals;
    [SerializeField]
    List<GameObject> components = new List<GameObject>();
    [SerializeField]
    Vector2 gridSize;

    [SerializeField]
    GameObject temp;
    public MG3Level level;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public List<GameObject> GetList()
    {
        return components;
    }
    void Start()
    {
        manager = FindFirstObjectByType<MiniGame3Manager>();
        level = manager.SelectedLevel[0];
        setup();
    }
    public Vector2 GetGridSize()
    {
        return gridSize;
    }

    // Update is called once per frame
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

        for (int i =0;i<grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                Instantiate(temp, new Vector2(i, j), Quaternion.identity, gameObject.transform);
            }
        }
        addItemToGrid(level.startPos, level.Start);
        addItemToGrid(level.endPos, level.end);
        for (int i = 0; i < level.barrierPositions.Length; i++)
        {
            addItemToGrid(level.barrierPositions[i], level.Barrier);
        }
        return 0;
    }
    public int PressGridSlot(Vector2 Position)
    {
        if (!manager.productionManger.productionActive)
        {
            Vector2 pos = new Vector2((int)Position.x, (int)Position.y);
            if (manager.ComponentInventory.GetSelected() == null)
            {
                if (manager.Remove && grid[(int)pos.x][(int)pos.y] != null)
                {
                    RemoveItemFromGrid(pos);
                    manager.SetRemove(false);
                }
            }
            else
            {
                if (addItemToGrid(pos, manager.ComponentInventory.GetSelected()) != null)
                {
                    manager.ComponentInventory.clearSelected();
                    manager.SetRemove(false);
                }
            }
        }
        return 0;
    }
    public GameObject addItemToGrid(Vector2 pos, GameObject toSpawn)
    {
        if (grid[(int)pos.x][(int)pos.y] == null)
        {
            GameObject spawned = Instantiate(toSpawn, pos, Quaternion.identity);
            grid[(int)pos.x][(int)pos.y] = spawned;
            components.Add(spawned);
            if(spawned.GetComponent<Component>() != null)
            {
                spawned.GetComponent<Component>().gridManager = this;
                if (spawned.GetComponent<Component>().GetUID()>0)
                {
                    manager.ComponentInventory.RemoveFromInventory(spawned.GetComponent<Component>().GetUID());
                }
            }
            return spawned;
        }
        return null;
    }
    public int RemoveItemFromGrid(Vector2 Index)
    {
        GameObject toDestory = grid[(int)Index.x][(int)Index.y];
        grid[(int)Index.x][(int)Index.y] = null;
        components.Remove(toDestory);
        if(toDestory.GetComponent<Component>()!= null)
        {
            manager.ComponentInventory.AddToInventory(toDestory.GetComponent<Component>().GetUID());
        }
        Destroy(toDestory);
        return 0;
    }
    public GameObject GetObjectAtIndex(Vector2 Index)
    {
        if (grid[(int)Index.x][(int)Index.y] == null)
        {
            return null;
        }
        else
        {
<<<<<<< HEAD
=======
<<<<<<< Updated upstream
            return grid[(int)Index.y][(int)Index.x];
=======
>>>>>>> MG3/CourseWork
            return grid[(int)Index.x][(int)Index.y];
        }
    }
    public bool OutOfBounds(Vector2 GoalIndex)
    {
<<<<<<< HEAD
        Debug.Log(GoalIndex);
=======
>>>>>>> MG3/CourseWork
        if(GoalIndex.x> gridSize.x-1 || GoalIndex.x < 0 || GoalIndex.y > gridSize.y-1 || GoalIndex.y < 0)
        {
            return true;
        }
        else
        {
            return false;
<<<<<<< HEAD
=======
>>>>>>> Stashed changes
>>>>>>> MG3/CourseWork
        }
    }
    public int MoveOnGrid(Vector2 CurrentIndex,Vector2 GoalIndex)
    {
        if (!OutOfBounds(GoalIndex))
        {
<<<<<<< HEAD
=======
<<<<<<< Updated upstream
            return 1;
=======
>>>>>>> MG3/CourseWork
            if (grid[(int)CurrentIndex.x][(int)CurrentIndex.y] == null)
            {
                return 1;
            }
            GameObject Move = grid[(int)CurrentIndex.x][(int)CurrentIndex.y];
<<<<<<< HEAD
            if (grid[(int)GoalIndex.x][(int)GoalIndex.y] == null)
            {
                Move.transform.position = GoalIndex;
                grid[(int)GoalIndex.x][(int)GoalIndex.y] = Move;
                grid[(int)CurrentIndex.x][(int)CurrentIndex.y] = null;
                return 0;
=======
            bool canMove = Move.GetComponent<Component>() != null ? Move.GetComponent<Component>().canBeMoved: true;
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
                manager.GainScore();
>>>>>>> MG3/CourseWork
            }
            else
            {
                return 1;
            }
<<<<<<< HEAD
=======
>>>>>>> Stashed changes
>>>>>>> MG3/CourseWork
        }
        return 1;
    }
}
