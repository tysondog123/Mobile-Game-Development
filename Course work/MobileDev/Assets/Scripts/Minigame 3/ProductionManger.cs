using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using System.Threading;

public class productionManger : MonoBehaviour
{
    int current=0;
    MiniGame3Manager manager;
    List<GameObject> Components = new List<GameObject>();
    public bool productionActive = false;
    private void Start()
    {
        manager = FindFirstObjectByType<MiniGame3Manager>();
    }
    public void startProduction()
    {
        productionActive = true;
        Components = manager.gridManager.GetList();
        if(Components.Count > 0)
        {
            StartCoroutine(Productuion());
        }
       
    }
    IEnumerator Productuion()
    {
<<<<<<< Updated upstream
        Components[current].GetComponent<Component>().Activate();
        StartCoroutine(Components[current].GetComponent<Component>().Flash());
        yield return new WaitForSeconds(.5f);
=======
        Component currentCom;
        if (Components[current].GetComponent<Component>()!= null)
        {
            currentCom = Components[current].GetComponent<Component>();
            if (currentCom.canBeMoved)
            {
                StartCoroutine(currentCom.Flash());
                yield return new WaitForSeconds(.5f);
            }
            else
            {
                currentCom.Activate();
            }
        }
>>>>>>> Stashed changes
        current++;
        if (current+1 > Components.Count)
        {
            yield return new WaitForSeconds(.5f);
            current = 0;
        }

        StartCoroutine(Productuion());
    }
}
