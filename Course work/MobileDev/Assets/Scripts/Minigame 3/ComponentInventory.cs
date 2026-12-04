using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

using Button = UnityEngine.UI.Button;
using Image = UnityEngine.UI.Image;

public class ComponentInventory : MonoBehaviour
{
    [SerializeField]
    Button[] Option;
    GameObject currentlySelected;
    [SerializeField]
    GameObject[] Components;
    public int[] numberInInventory;
    public void setup()
    {
        for(int i =0; i < numberInInventory.Length; i++)
        {
            if(numberInInventory[i] <= 0)
            {
                Option[i].GetComponent<Button>().interactable = false;
                Option[i].transform.GetChild(0).GetComponent<Image>().color = Color.gray;
            }
        }
    }
    public GameObject GetSelected()
    {
        return currentlySelected;
    }
    public void ChangeSelected(int UID)
    {
        foreach(var component in Components)
        {
            Component type =component.GetComponent<Component>();
            if (type.GetUID() == UID)
            {
                currentlySelected = component;
                return;
            }
        }
        Debug.LogWarning("There is no component with that UID");
        return;
    }
    public void clearSelected()
    {
        currentlySelected = null;
    }
    public void RemoveFromInventory(int index)
    {
        numberInInventory[index-1]--;
        Debug.Log(index);
        if(numberInInventory[index-1] <= 0)
        {
            Option[index - 1].GetComponent<Button>().interactable = false;
            Option[index - 1].transform.GetChild(0).GetComponent<Image>().color = Color.gray;
        }
    }
    public void AddToInventory(int index)
    {
        numberInInventory[index]++;
        if (numberInInventory[index] > 0)
        {
            Option[index - 1].GetComponent<Button>().interactable = true;
            Option[index - 1].transform.GetChild(0).GetComponent<Image>().color = Color.white;
        }
    }
}
