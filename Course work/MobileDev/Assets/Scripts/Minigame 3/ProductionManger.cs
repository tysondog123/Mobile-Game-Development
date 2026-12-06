using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEditor.VersionControl;
using UnityEngine;

public class productionManger : MonoBehaviour
{
    int current=0;
    MiniGame3Manager manager;
    [SerializeField]
    List<GameObject> Components = new List<GameObject>();
    public bool productionActive = false;
    [SerializeField]
    float ProductionSpeed;
    float productionMulti=1;
    public bool continueProduction =true;
    private void Start()
    {
        manager = FindFirstObjectByType<MiniGame3Manager>();
    }
    public void startProduction()
    {
        productionActive = true;
        Components = manager.gridManager.GetList();
        List<GameObject> sortedComponents = Components.OrderBy(GameObject => GameObject.GetComponent<Component>().priorityOrder).ToList();
        Components = sortedComponents;
        if (Components.Count > 0)
        {
            StartCoroutine(Productuion());
        }
       
    }
    IEnumerator Productuion()
    {
        if (continueProduction)
        {
            Component currentCom;
            float speed = ProductionSpeed / productionMulti;
            if (Components[current].GetComponent<Component>() != null)
            {
                currentCom = Components[current].GetComponent<Component>();
                if (currentCom.canBeMoved)
                {
                    StartCoroutine(currentCom.Flash((speed / 3) * 2));
                    yield return new WaitForSeconds(speed);
                }
                else
                {
                    currentCom.Activate();
                }
            }
            current++;
            if (current + 1 > Components.Count)
            {
                yield return new WaitForSeconds(speed);
                current = 0;
            }

            StartCoroutine(Productuion());
        }
    }
    public void IncreaseProductionSpeed()
    {
        switch (productionMulti) 
        {
            default:
                productionMulti = 1;
                break;
            case 1:
                productionMulti = 2;
                break;
            case 2:
                productionMulti = 4;
                break;
            case 4:
                productionMulti = 1;
                break;
        
        }
    }
}
