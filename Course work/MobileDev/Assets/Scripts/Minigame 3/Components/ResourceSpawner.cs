using UnityEngine;

class ResourceSpawner : Component
{
    [SerializeField]
    GameObject Resource;
    GameObject SpawnedResource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    public override int Activate()
    {
        if (SpawnedResource==null)
        {
            SpawnedResource = gridManager.addItemToGrid(transform.position + new Vector3(0,-1,0), Resource);
        }
        return 0;
    }
}
